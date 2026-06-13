import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { BugService } from '../../../../core/services/bug.service';
import { ToastService } from '../../../../core/services/toast.service';
import { BugStatusLabels } from '../../../../core/models/bug.model';

@Component({
  selector: 'app-bug-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './bug-form.component.html',
  styleUrl: './bug-form.component.scss'
})
export class BugFormComponent implements OnInit {
  form!: FormGroup;
  isEditMode = false;
  bugId: number | null = null;
  submitting = false;

  statusOptions = Object.entries(BugStatusLabels).map(([id, label]) => ({
    id: Number(id), label
  }));

  constructor(
    private fb: FormBuilder,
    private bugService: BugService,
    private toast: ToastService,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      title:       ['', [Validators.required, Validators.maxLength(200)]],
      description: ['', Validators.required],
      reportedBy:  ['', [Validators.required, Validators.maxLength(100)]],
      assignedTo:  [''],
      status:      [1, Validators.required]
    });

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.bugId = Number(id);
      this.bugService.getById(this.bugId).subscribe(bug => {
        this.form.patchValue({
          title: bug.title, description: bug.description,
          reportedBy: bug.reportedBy, assignedTo: bug.assignedTo ?? '',
          status: bug.statusId
        });
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.submitting = true;
    const payload = this.form.value;
    const request$ = this.isEditMode && this.bugId
      ? this.bugService.update(this.bugId, payload)
      : this.bugService.create(payload);

    request$.subscribe({
      next: () => {
        this.toast.showSuccess(this.isEditMode ? 'Bug updated!' : 'Bug reported!');
        this.router.navigate(['/bugs']);
      },
      error: () => { this.submitting = false; }
    });
  }

  isInvalid(field: string): boolean {
    const ctrl = this.form.get(field);
    return !!(ctrl?.invalid && (ctrl.dirty || ctrl.touched));
  }
}
