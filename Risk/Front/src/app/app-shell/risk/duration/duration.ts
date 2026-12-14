import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Duration } from '../../../core/models/Duration';
import { DurationService } from '../../../services/duration.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-duration',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DurationComponent extends RiskPage<DurationService, Duration> {
  constructor() {
    super(inject(DurationService), 'Duration', [
      {"key": "durationDescription", "label": "شرح مدت", "kind": "text", "required": true, "limit": 100},
      {"key": "durationNumber", "label": "عدد مدت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
