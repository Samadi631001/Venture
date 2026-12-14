import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalParameter } from '../../../core/models/EnvironmentalParameter';
import { EnvironmentalParameterService } from '../../../services/environmental-parameter.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-parameter',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalParameterComponent extends RiskPage<EnvironmentalParameterService, EnvironmentalParameter> {
  constructor() {
    super(inject(EnvironmentalParameterService), 'EnvironmentalParameter', [
      {"key": "parent", "label": "والد", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "levelNo", "label": "شماره سطح", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "code", "label": "کد", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "isLastLevel", "label": "آخرین سطح", "kind": "boolean"},
      {"key": "title", "label": "عنوان", "kind": "text", "limit": 100},
      {"key": "score", "label": "امتیاز", "kind": "decimal"},
      {"key": "totalCode", "label": "کد کامل", "kind": "text", "limit": 50},
      {"key": "pollutantTitle", "label": "عنوان آلاینده", "kind": "text", "limit": 200},
      {"key": "measuringUnit", "label": "واحد سنجش", "kind": "text", "limit": 25},
      {"key": "acceptableLimit", "label": "حد مجاز", "kind": "text", "limit": 10}
    ]);
  }
}
