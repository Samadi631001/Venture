import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ControlDetail } from '../../../core/models/ControlDetail';
import { ControlDetailService } from '../../../services/control-detail.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-control-detail',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ControlDetailComponent extends RiskPage<ControlDetailService, ControlDetail> {
  constructor() {
    super(inject(ControlDetailService), 'ControlDetail', [
      {"key": "controlHeaderId", "label": "برنامه‌های کنترل", "kind": "choice", "source": "ControlHeader", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "startDate", "label": "تاریخ شروع", "kind": "date", "limit": 10},
      {"key": "endDate", "label": "تاریخ پایان", "kind": "date", "limit": 10},
      {"key": "projectDetailId", "label": "شناسه جزئیات پروژه", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 300},
      {"key": "resources", "label": "منابع", "kind": "text", "limit": 1000},
      {"key": "executorPositionGuid", "label": "سمت مجری", "kind": "position"}
    ]);
  }
}
