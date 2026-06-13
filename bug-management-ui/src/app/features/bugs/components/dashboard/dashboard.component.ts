import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { BugSummary, BugStatus } from '../../../../core/models/bug.model';
import { BugService } from '../../../../core/services/bug.service';

interface StatusCard {
  label: string;
  count: number;
  statusId: number;
  colorClass: string;
  icon: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  summary: BugSummary | null = null;
  statusCards: StatusCard[] = [];

  constructor(private bugService: BugService) {}

  ngOnInit(): void {
    this.bugService.getSummary().subscribe(data => {
      this.summary = data;
      this.statusCards = [
        { label: 'Open',             count: data.open,           statusId: BugStatus.Open,           colorClass: 'card--open',     icon: '🔴' },
        { label: 'Work In Progress', count: data.workInProgress, statusId: BugStatus.WorkInProgress, colorClass: 'card--wip',      icon: '🔵' },
        { label: 'Hold',             count: data.hold,           statusId: BugStatus.Hold,           colorClass: 'card--hold',     icon: '🟡' },
        { label: 'Closed',           count: data.closed,         statusId: BugStatus.Closed,         colorClass: 'card--closed',   icon: '🟢' },
        { label: 'Rejected',         count: data.rejected,       statusId: BugStatus.Rejected,       colorClass: 'card--rejected', icon: '⚫' },
      ];
    });
  }
}
