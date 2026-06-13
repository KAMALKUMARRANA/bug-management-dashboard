import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { BugService } from '../../../../core/services/bug.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Bug, BugStatusLabels } from '../../../../core/models/bug.model';

@Component({
  selector: 'app-bug-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './bug-list.component.html',
  styleUrl: './bug-list.component.scss'
})
export class BugListComponent implements OnInit {
  bugs: Bug[] = [];
  filtered: Bug[] = [];
  loading = false;
  searchTerm = '';
  selectedStatus: number | null = null;

  statusOptions = Object.entries(BugStatusLabels).map(([id, label]) => ({
    id: Number(id), label
  }));

  constructor(private bugService: BugService, private toast: ToastService) {}

  ngOnInit(): void { this.loadBugs(); }

  loadBugs(): void {
    this.loading = true;
    this.bugService.getAll(this.selectedStatus ?? undefined).subscribe({
      next: bugs => { this.bugs = bugs; this.applySearch(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  applySearch(): void {
    const term = this.searchTerm.toLowerCase();
    this.filtered = term
      ? this.bugs.filter(b =>
          b.title.toLowerCase().includes(term) ||
          b.reportedBy.toLowerCase().includes(term))
      : [...this.bugs];
  }

  confirmDelete(bug: Bug): void {
    if (!confirm(`Delete bug #${bug.id}: "${bug.title}"?`)) return;
    this.bugService.delete(bug.id).subscribe({
      next: () => { this.toast.showSuccess(`Bug #${bug.id} deleted.`); this.loadBugs(); }
    });
  }

  getBadgeClass(statusId: number): string {
    const map: Record<number, string> = {
      1: 'badge--open', 2: 'badge--wip', 3: 'badge--hold',
      4: 'badge--closed', 5: 'badge--rejected'
    };
    return map[statusId] ?? '';
  }
}
