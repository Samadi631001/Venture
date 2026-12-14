import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';
import { MatrixCell } from '../core/models/MatrixCell';

@Injectable({ providedIn: 'root' })
export class RiskGradeService extends ServiceBase {
  constructor() { super('RiskGrade'); }

  getMatrix() {
    return this.httpService.getAll<MatrixCell[]>(this.baseUrl + '/GetMatrix');
  }
}
