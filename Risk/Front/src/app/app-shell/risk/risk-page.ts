import { ApproachService } from '../../services/approach.service';
import { CompatibilityService } from '../../services/compatibility.service';
import { ComplexityService } from '../../services/complexity.service';
import { ConsequenceService } from '../../services/consequence.service';
import { ControlHeaderService } from '../../services/control-header.service';
import { DominoEffectService } from '../../services/domino-effect.service';
import { DurationService } from '../../services/duration.service';
import { EnvironmentalActivityService } from '../../services/environmental-activity.service';
import { EnvironmentalAssessmentService } from '../../services/environmental-assessment.service';
import { EnvironmentalAssessmentDetailService } from '../../services/environmental-assessment-detail.service';
import { EnvironmentalParameterService } from '../../services/environmental-parameter.service';
import { EnvironmentalTemplateActivityService } from '../../services/environmental-template-activity.service';
import { EnvironmentalTemplateUnitService } from '../../services/environmental-template-unit.service';
import { FormDefinitionService } from '../../services/form-definition.service';
import { HazardTypeService } from '../../services/hazard-type.service';
import { ImpactService } from '../../services/impact.service';
import { ImpactScopeService } from '../../services/impact-scope.service';
import { ImportLayoutService } from '../../services/import-layout.service';
import { IntensityService } from '../../services/intensity.service';
import { InternalRiskTypeService } from '../../services/internal-risk-type.service';
import { JobHazardService } from '../../services/job-hazard.service';
import { JobHazardPeriodService } from '../../services/job-hazard-period.service';
import { ProbabilityService } from '../../services/probability.service';
import { ProcessPeriodService } from '../../services/process-period.service';
import { ProcessStepService } from '../../services/process-step.service';
import { RiskAnalysisService } from '../../services/risk-analysis.service';
import { RiskAssessmentFormService } from '../../services/risk-assessment-form.service';
import { RiskDetailService } from '../../services/risk-detail.service';
import { RiskHeaderService } from '../../services/risk-header.service';
import { RiskIdentificationService } from '../../services/risk-identification.service';
import { RiskRecordService } from '../../services/risk-record.service';
import { RiskSeverityService } from '../../services/risk-severity.service';
import { RiskStrategyService } from '../../services/risk-strategy.service';
import { RiskTypeService } from '../../services/risk-type.service';
import { StrategyImpactItemService } from '../../services/strategy-impact-item.service';
import { UrgencyService } from '../../services/urgency.service';
import { VentureService } from '../../services/venture.service';
import { VentureColumnService } from '../../services/venture-column.service';
import { VentureControlStatusService } from '../../services/venture-control-status.service';
import { VentureControlTypeService } from '../../services/venture-control-type.service';
import { VenturePeriodService } from '../../services/venture-period.service';
import { VentureProbabilityService } from '../../services/venture-probability.service';
import { VentureResponseService } from '../../services/venture-response.service';
import { VentureResponsibilityService } from '../../services/venture-responsibility.service';
import { RiskAccessService } from '../../services/risk-access.service';
import { stages } from '../../core/models/WorkflowStatus';
import { Directive, inject, signal, computed } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ServiceBase } from '../../services/framework-services/service.base';
import { SessionStore } from '../../core/auth/session.store';
import { ModalFormBaseComponent } from '../../shared/modal/modal-form-base';
import { WorkflowService } from '../../services/workflow.service';
import { RiskGradeService } from '../../services/risk-grade.service';
import { MatrixCell } from '../../core/models/MatrixCell';
import { menu, normalize } from '../menu';
import { InboxService } from '../../services/inbox.service';

interface Field {
  key: string;
  label: string;
  kind: 'text' | 'number' | 'decimal' | 'unit' | 'position' | 'choice' | 'boolean' | 'date';
  readonly?: boolean;
  source?: string;
}
export interface Row {
  isPending?: boolean;
  stage?: number;
  documentKind?: string;
  documentGuid?: string;
  guid: string;
  revision: number;
  id: number;
  receiverPositionGuid?: string;
  isRead?: boolean | null;
}
interface Option {
  id?: number;
  guid: string;
  title: string;
  unitTitle?: string | null;
}
@Directive()
export abstract class RiskPage<S extends ServiceBase, R extends Row> extends ModalFormBaseComponent<S, R> {
  readonly stages = stages;
  readonly hasFlow: boolean;
  readonly pending = computed(() => this.records().filter((r) => r.isPending).length);
  readonly children: Record<string, { name: string; field: string; label: string }[]> = {
    RiskHeader: [
      { name: 'RiskDetail', field: 'riskHeaderId', label: 'عامل ریسک' },
      { name: 'RiskIdentification', field: 'riskHeaderId', label: 'شناسنامه' },
    ],
    ControlHeader: [{ name: 'ControlDetail', field: 'controlHeaderId', label: 'فعالیت' }],
    Venture: [
      { name: 'VentureAnalysis', field: 'ventureId', label: 'تحلیل' },
      { name: 'VentureControl', field: 'ventureId', label: 'اقدام کنترلی' },
    ],
    JobHazard: [
      { name: 'JobHazardFactor', field: 'jobHazardId', label: 'عامل' },
      { name: 'JobHazardAnalysis', field: 'jobHazardId', label: 'تحلیل' },
      { name: 'VentureControl', field: 'jobHazardId', label: 'اقدام کنترلی' },
    ],
    EnvironmentalAssessment: [
      { name: 'EnvironmentalAssessmentDetail', field: 'environmentalAssessmentId', label: 'جنبه و اثر' },
    ],
    EnvironmentalAssessmentDetail: [
      { name: 'VentureControl', field: 'environmentalAssessmentDetailId', label: 'اقدام کنترلی' },
    ],
  };
  childPath(name: string) {
    return '/' + menu.find((x) => x.name === name)!.path;
  }
  flowTitle(kind?: string) {
    return menu.find((x) => x.name === kind)?.title ?? 'ارجاع';
  }
  flowChanged() {
    this.refreshList();
    this.inbox.refresh();
    this.toastService.success('اقدام ثبت شد.');
  }
  readonly session = inject(SessionStore);
  readonly inbox = inject(InboxService);
  private readonly sources: Record<string, ServiceBase> = {
    Approach: inject(ApproachService),
    Compatibility: inject(CompatibilityService),
    Complexity: inject(ComplexityService),
    Consequence: inject(ConsequenceService),
    ControlHeader: inject(ControlHeaderService),
    DominoEffect: inject(DominoEffectService),
    Duration: inject(DurationService),
    EnvironmentalActivity: inject(EnvironmentalActivityService),
    EnvironmentalAssessment: inject(EnvironmentalAssessmentService),
    EnvironmentalAssessmentDetail: inject(EnvironmentalAssessmentDetailService),
    EnvironmentalParameter: inject(EnvironmentalParameterService),
    EnvironmentalTemplateActivity: inject(EnvironmentalTemplateActivityService),
    EnvironmentalTemplateUnit: inject(EnvironmentalTemplateUnitService),
    FormDefinition: inject(FormDefinitionService),
    HazardType: inject(HazardTypeService),
    Impact: inject(ImpactService),
    ImpactScope: inject(ImpactScopeService),
    ImportLayout: inject(ImportLayoutService),
    Intensity: inject(IntensityService),
    InternalRiskType: inject(InternalRiskTypeService),
    JobHazard: inject(JobHazardService),
    JobHazardPeriod: inject(JobHazardPeriodService),
    Probability: inject(ProbabilityService),
    ProcessPeriod: inject(ProcessPeriodService),
    ProcessStep: inject(ProcessStepService),
    RiskAnalysis: inject(RiskAnalysisService),
    RiskAssessmentForm: inject(RiskAssessmentFormService),
    RiskDetail: inject(RiskDetailService),
    RiskHeader: inject(RiskHeaderService),
    RiskIdentification: inject(RiskIdentificationService),
    RiskRecord: inject(RiskRecordService),
    RiskSeverity: inject(RiskSeverityService),
    RiskStrategy: inject(RiskStrategyService),
    RiskType: inject(RiskTypeService),
    StrategyImpactItem: inject(StrategyImpactItemService),
    Urgency: inject(UrgencyService),
    Venture: inject(VentureService),
    VentureColumn: inject(VentureColumnService),
    VentureControlStatus: inject(VentureControlStatusService),
    VentureControlType: inject(VentureControlTypeService),
    VenturePeriod: inject(VenturePeriodService),
    VentureProbability: inject(VentureProbabilityService),
    VentureResponse: inject(VentureResponseService),
    VentureResponsibility: inject(VentureResponsibilityService),
  };
  private readonly access = inject(RiskAccessService);
  private route = inject(ActivatedRoute);
  readonly filter = signal('');
  readonly page = signal(0);
  readonly tab = signal('all');
  readonly matrix = signal<MatrixCell[]>([]);
  readonly matrixError = signal(false);
  readonly showMatrix = signal(false);
  readonly options = signal<Partial<Record<string, Option[]>>>({});
  readonly failed = signal<string[]>([]);
  readonly detail = signal<R | null>(null);
  readonly info;
  readonly editable;
  readonly columns;
  readonly perPage = 12;
  readonly sort = signal({ key: 'id', dir: -1 });
  readonly filtered = computed(() => {
    const text = normalize(this.filter());
    const { key, dir } = this.sort();
    return this.selectedRows()
      .filter((r) => {
        if (this.tab() === 'pending' && !r.isPending) return false;
        if (this.tab() === 'in' && !this.incoming(r)) return false;
        if (this.tab() === 'unread' && (!this.incoming(r) || r.isRead)) return false;
        if (this.tab() === 'out' && this.value(r, 'senderPositionGuid') !== this.session.active()?.positionGuid)
          return false;
        return (
          !text ||
          normalize(
            [
              r.id,
              r.stage ? stages[r.stage] : '',
              r.documentKind ? this.flowTitle(r.documentKind) : '',
              ...this.fields.map((f) => this.display(r, f)),
            ].join(' '),
          ).includes(text)
        );
      })
      .sort(
        (a, b) =>
          dir *
          String(this.value(a, key) ?? '').localeCompare(String(this.value(b, key) ?? ''), 'fa', {
            numeric: true,
          }),
      );
  });
  readonly last = computed(() => Math.max(0, Math.ceil(this.filtered().length / this.perPage) - 1));
  readonly current = computed(() => Math.min(this.page(), this.last()));
  readonly visible = computed<(R & Row)[]>(() =>
    this.filtered().slice(this.current() * this.perPage, (this.current() + 1) * this.perPage),
  );
  readonly probabilities = computed(() => [
    ...new Map(this.matrix().map((c) => [c.probabilityGuid, c.probability])).entries(),
  ]);
  readonly consequences = computed(() => [
    ...new Map(this.matrix().map((c) => [c.consequenceGuid, c.consequence])).entries(),
  ]);
  constructor(
    service: S,
    readonly name: string,
    readonly fields: Field[],
  ) {
    super();
    this.hasFlow = ['JobHazard', 'EnvironmentalAssessment', 'Venture'].includes(name);
    this.service = service;
    this.info = menu.find((x) => x.name === name)!;
    this.editable = fields.filter((f) => !f.readonly);
    const priority = [
      'description',
      'title',
      'name',
      'comment',
      'date',
      'unitGuid',
      'receiverPositionGuid',
      'senderPositionGuid',
      'isRead',
      'riskRecordId',
      'previousAnalysisDate',
      'newAnalysisDate',
      'actionDate',
      'startDate',
      'endDate',
    ];
    const rank = (f: Field) => (priority.includes(f.key) ? priority.indexOf(f.key) : 100);
    this.columns = [...fields].sort((a, b) => rank(a) - rank(b)).slice(0, 5);
    const { parent, field } = this.route.snapshot.queryParams;
    if (
      Number.isSafeInteger(Number(parent)) &&
      Number(parent) > 0 &&
      Object.values(this.children)
        .flat()
        .some((c) => c.name === name && c.field === field)
    ) {
      this.afterReset.subscribe(() => this.form()?.get(field)?.setValue(Number(parent)));
    }
    this.afterFormSubmit.subscribe(() => this.changed());
    this.afterDelete.subscribe(() => this.changed());
    this.afterListFetch.subscribe(() => {
      this.detail.set(null);
      const row = this.records().find((r) => r.id === Number(this.route.snapshot.queryParams['id']));
      if (row) this.inspect(row.guid);
    });
  }
  public isFieldInvalid(key: string): boolean {
    const control = this.form()?.get(key);
    return !!(control?.invalid && (control.touched || control.dirty));
  }

  public getFieldError(key: string): string {
    const errors = this.form()?.get(key)?.errors;
    if (errors?.['required']) return 'تکمیل این فیلد الزامی است.';
    if (errors?.['maxlength']) return 'حداکثر ' + errors['maxlength'].requiredLength + ' نویسه وارد کنید.';
    return this.fields.find((f) => f.key === key)?.kind === 'date'
      ? 'تاریخ را به صورت 1405/01/01 وارد کنید.'
      : 'مقدار وارد شده معتبر نیست.';
  }

  override ngOnInit() {
    super.ngOnInit();
    this.loadOptions();
    this.refreshMatrix();
    if (this.name === 'Workflow')
      this.inbox.arrivals.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.refreshList());
  }
  override ngAfterViewInit() {
    const query = this.route.snapshot.queryParams;
    if (query['unread'] && this.name === 'Workflow') this.tab.set('unread');
    if (query['matrix'] && this.name === 'RiskGrade') this.showMatrix.set(true);
    if (query['new'] && this.session.hasAnyPermission(this.name + '.Write'))
      queueMicrotask(() => {
        if (!this.destroyRef.destroyed) this.openOpsModal();
      });
  }
  private changed() {
    this.refreshMatrix();
    if (this.name === 'Workflow') this.inbox.refresh();
  }
  refreshMatrix() {
    if (this.service instanceof RiskGradeService)
      this.service
        .getMatrix()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (cells) => {
            this.matrix.set(cells);
            this.matrixError.set(false);
          },
          error: () => this.matrixError.set(true),
        });
  }
  cell(p: string, c: string) {
    return this.matrix().find((x) => x.probabilityGuid === p && x.consequenceGuid === c);
  }
  source(f: Field) {
    return f.source || f.kind;
  }
  loadOptions() {
    this.failed.set([]);
    const sources = new Set(
      this.fields.filter((f) => f.source || ['unit', 'position'].includes(f.kind)).map((f) => this.source(f)),
    );
    for (const source of sources) {
      if (!['unit', 'position'].includes(source) && !this.session.hasAnyPermission(source + '.Read')) {
        this.failed.update((xs) => [...xs, source]);
        continue;
      }
      const options = source === 'unit'
        ? this.access.getUnits()
        : source === 'position'
          ? this.access.getOrganizationPositions()
          : this.sources[source].getForCombo<Option[]>();
      options
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: (data) => this.options.update((all) => ({ ...all, [source]: data })),
          error: () => this.failed.update((xs) => [...xs, source]),
        });
    }
  }
  choices(f: Field) {
    return this.options()[this.source(f)] ?? [];
  }
  optionTitle(o: Option) {
    return o.title + (o.unitTitle ? ' · ' + o.unitTitle : '');
  }
  value(r: R, key: string) {
    return (r as unknown as Record<string, unknown>)[key];
  }
  display(r: R, f: Field) {
    const v = this.value(r, f.key);
    if (v === null || v === undefined || v === '') return '—';
    if (f.kind === 'boolean') return v ? 'بله' : 'خیر';
    const o = this.choices(f).find((x) => (f.source ? x.id : x.guid) === v);
    return o ? this.optionTitle(o) : String(v);
  }
  search(text: string) {
    this.filter.set(text);
    this.page.set(0);
  }
  order(key: string) {
    this.sort.update((s) => ({ key, dir: s.key === key ? -s.dir : 1 }));
    this.page.set(0);
  }
  incoming(r: R) {
    return r.receiverPositionGuid === this.session.active()?.positionGuid;
  }
  read(r: R) {
    if (this.service instanceof WorkflowService && this.incoming(r) && !r.isRead)
      this.service
        .markRead(r.guid, r.revision)
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe({
          next: () => {
            this.refreshList();
            this.inbox.refresh();
          },
          error: (e) => this.toastService.error(e.message),
        });
  }
  inspect(guid: string) {
    this.service
      .getForEdit<R>(guid)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (row) => {
          this.detail.set(row);
          requestAnimationFrame(() => {
            if (!this.destroyRef.destroyed)
              document.querySelector('.details')?.scrollIntoView({ block: 'nearest' });
          });
        },
        error: (e) => this.toastService.error(e.message),
      });
  }
  override submit(action: string) {
    const form = this.form()!;
    if (
      this.name === 'VentureControl' &&
      ['ventureId', 'jobHazardId', 'environmentalAssessmentDetailId'].filter((k) => form.value[k]).length !== 1
    ) {
      this.toastService.error('فقط یکی از سه مقصد ریسک سازمانی، مخاطره شغلی یا جزئیات جنبه را انتخاب کنید.');
      return;
    }
    for (const f of this.editable) {
      const control = form.get(f.key)!;
      if (f.kind === 'date' && control.value) control.setValue(normalize(control.value).replace(/-/g, '/'));
    }
    if (form.invalid) this.toastService.error('فیلدهای مشخص‌شده را بررسی کنید.');
    super.submit(action);
  }
}
