import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { HazardType } from '../../../core/models/HazardType';
import { HazardTypeService } from '../../../services/hazard-type.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-hazard-type',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HazardTypeComponent extends RiskPage<HazardTypeService, HazardType> {
  constructor() {
    super(inject(HazardTypeService), 'HazardType', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 50}
    ]);
  }
}
