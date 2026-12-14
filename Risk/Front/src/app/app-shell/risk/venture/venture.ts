import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Venture } from '../../../core/models/Venture';
import { VentureService } from '../../../services/venture.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureComponent extends RiskPage<VentureService, Venture> {
  constructor() {
    super(inject(VentureService), 'Venture', [
      {"key": "internalRiskTypeId", "label": "انواع ریسک داخلی", "kind": "choice", "source": "InternalRiskType", "min": -2147483648, "max": 2147483647},
      {"key": "formNumber", "label": "شماره فرم", "kind": "text", "limit": 10},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767},
      {"key": "description", "label": "شرح", "kind": "text", "limit": 2000},
      {"key": "ventureIdentity", "label": "ماهیت ریسک", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "dateWrite", "label": "تاریخ تنظیم", "kind": "date", "limit": 10},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "impactId", "label": "اثرگذاری", "kind": "choice", "source": "Impact", "min": -2147483648, "max": 2147483647},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "periodId", "label": "دوره", "kind": "choice", "source": "VenturePeriod", "min": -2147483648, "max": 2147483647},
      {"key": "ventureResponseId", "label": "پاسخ به ریسک", "kind": "choice", "source": "VentureResponse", "min": -2147483648, "max": 2147483647},
      {"key": "topReport", "label": "گزارش مدیریت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "manageChangeNo", "label": "شماره مدیریت تغییر", "kind": "text", "limit": 11},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
