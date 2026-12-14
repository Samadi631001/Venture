import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureMerge } from '../../../core/models/VentureMerge';
import { VentureMergeService } from '../../../services/venture-merge.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-merge',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureMergeComponent extends RiskPage<VentureMergeService, VentureMerge> {
  constructor() {
    super(inject(VentureMergeService), 'VentureMerge', [
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "relatedId", "label": "شناسه مرتبط", "kind": "choice", "source": "Venture", "min": -2147483648, "max": 2147483647},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "lastProcessStepId", "label": "آخرین مرحله فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
