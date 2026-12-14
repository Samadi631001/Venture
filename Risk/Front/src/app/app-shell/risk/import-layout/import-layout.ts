import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ImportLayout } from '../../../core/models/ImportLayout';
import { ImportLayoutService } from '../../../services/import-layout.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-import-layout',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImportLayoutComponent extends RiskPage<ImportLayoutService, ImportLayout> {
  constructor() {
    super(inject(ImportLayoutService), 'ImportLayout', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 50},
      {"key": "separator", "label": "جداکننده", "kind": "text", "limit": 10},
      {"key": "fileType", "label": "نوع فایل", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
