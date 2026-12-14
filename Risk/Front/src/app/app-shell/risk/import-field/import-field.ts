import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ImportField } from '../../../core/models/ImportField';
import { ImportFieldService } from '../../../services/import-field.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-import-field',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImportFieldComponent extends RiskPage<ImportFieldService, ImportField> {
  constructor() {
    super(inject(ImportFieldService), 'ImportField', [
      {"key": "importLayoutId", "label": "ساختارهای ورود اطلاعات", "kind": "choice", "source": "ImportLayout", "min": -2147483648, "max": 2147483647},
      {"key": "rowNumber", "label": "ردیف", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "lName", "label": "نام لاتین", "kind": "text", "limit": 20},
      {"key": "fName", "label": "نام فارسی", "kind": "text", "limit": 50},
      {"key": "fieldType", "label": "نوع فیلد", "kind": "number", "min": -32768, "max": 32767},
      {"key": "columnNumber", "label": "شماره ستون", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "characterCount", "label": "تعداد نویسه", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "startIndex", "label": "موقعیت شروع", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
