import { RiskRecordService } from '../../services/risk-record.service';
import { RiskAnalysisService } from '../../services/risk-analysis.service';
import { ControlDetailService } from '../../services/control-detail.service';
import { WorkflowService } from '../../services/workflow.service';
import { JobHazardService } from '../../services/job-hazard.service';
import { EnvironmentalAssessmentService } from '../../services/environmental-assessment.service';
import { VentureService } from '../../services/venture.service';
import { ServiceBase } from '../../services/framework-services/service.base';
import { Component, inject, signal, computed, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionStore } from '../../core/auth/session.store';
import { InboxService } from '../../services/inbox.service';
import { menu } from '../menu';

interface Entry {
  id: number;
  description?: string;
  title?: string;
  date?: string;
  riskRecordId?: number;
}
@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardComponent {
  readonly session = inject(SessionStore);
  readonly inbox = inject(InboxService);
  private readonly sources: Record<string, ServiceBase> = {
    RiskRecord: inject(RiskRecordService),
    RiskAnalysis: inject(RiskAnalysisService),
    ControlDetail: inject(ControlDetailService),
    Workflow: inject(WorkflowService),
    JobHazard: inject(JobHazardService),
    EnvironmentalAssessment: inject(EnvironmentalAssessmentService),
    Venture: inject(VentureService),
  };
  readonly today = new Intl.DateTimeFormat('fa-IR', { dateStyle: 'full' }).format(new Date());
  readonly greeting =
    new Date().getHours() < 12 ? 'صبح بخیر' : new Date().getHours() < 18 ? 'روز بخیر' : 'عصر بخیر';
  readonly data = signal<Record<string, Entry[]>>({});
  readonly errors = signal<string[]>([]);
  readonly links = menu.filter((x) => this.allowed(x.name));
  readonly cards = [
    { name: 'RiskRecord', icon: 'shield-halved', tone: 'sky', title: 'پرونده ریسک' },
    { name: 'RiskAnalysis', icon: 'chart-pie', tone: 'amber', title: 'تحلیل ثبت‌شده' },
    { name: 'ControlDetail', icon: 'list-check', tone: 'blue', title: 'اقدام کنترلی' },
    { name: 'Workflow', icon: 'envelope-open-text', tone: 'pink', title: 'ارجاع خوانده‌نشده' },
    { name: 'JobHazard', icon: 'helmet-safety', tone: 'sky', title: 'مخاطره شغلی' },
    { name: 'EnvironmentalAssessment', icon: 'leaf', tone: 'blue', title: 'ارزیابی محیط زیست' },
    { name: 'Venture', icon: 'compass', tone: 'amber', title: 'ریسک سازمانی' },
  ]
    .filter((x) => this.allowed(x.name))
    .slice(0, 4);
  readonly analysed = computed(() => {
    const ids = new Set(this.data()['RiskAnalysis']?.map((x) => x.riskRecordId));
    return this.data()['RiskRecord']?.filter((x) => ids.has(x.id)).length || 0;
  });
  readonly latest = computed(() => [...(this.data()['RiskRecord'] || [])].sort((a, b) => b.id - a.id).slice(0, 5));
  readonly percent = computed(() =>
    Math.round((this.analysed() * 100) / (this.data()['RiskRecord']?.length || 1)),
  );
  allowed(n: string) {
    return this.session.hasAnyPermission(n + '.Read');
  }
  url(n: string) {
    return '/' + menu.find((x) => x.name === n)!.path;
  }
  constructor() {
    for (const card of this.cards) {
      if (card.name === 'Workflow') continue;
      this.sources[card.name].getList<Entry[]>()
        .pipe(takeUntilDestroyed())
        .subscribe({
          next: (rows) => this.data.update((d) => ({ ...d, [card.name]: rows })),
          error: () => this.errors.update((e) => [...e, card.title]),
        });
    }
  }
}
