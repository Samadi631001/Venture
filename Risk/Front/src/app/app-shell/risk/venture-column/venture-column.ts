import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureColumn } from '../../../core/models/VentureColumn';
import { VentureColumnService } from '../../../services/venture-column.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-column',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureColumnComponent extends RiskPage<VentureColumnService, VentureColumn> {
  constructor() {
    super(inject(VentureColumnService), 'VentureColumn', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 100},
      {"key": "formDefinitionId", "label": "تعریف فرم‌ها", "kind": "choice", "source": "FormDefinition", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
