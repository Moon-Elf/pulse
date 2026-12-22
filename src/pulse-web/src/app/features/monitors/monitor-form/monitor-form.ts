import { ChangeDetectionStrategy, Component, EventEmitter, Input, OnChanges, Output, SimpleChanges, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateMonitorRequest } from '../../../core/models/create-monitor-request.model';
import { Monitor } from '../../../core/models/monitor.model';

@Component({
  selector: 'app-monitor-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './monitor-form.html',
  styleUrl: './monitor-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MonitorForm implements OnChanges {
  private readonly fb = inject(FormBuilder);

  @Input() monitor: Monitor | null = null;
  @Input() saving = false;
  @Input() errorMessage = '';
  @Output() readonly save = new EventEmitter<CreateMonitorRequest>();
  @Output() readonly cancel = new EventEmitter<void>();

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    targetUrl: ['', [Validators.required, Validators.maxLength(2048), Validators.pattern(/^https?:\/\/.+/i)]],
    checkIntervalSeconds: [60, [Validators.required, Validators.min(30), Validators.max(86400)]],
    timeoutSeconds: [10, [Validators.required, Validators.min(1), Validators.max(60)]],
    expectedStatusCode: [200, [Validators.required, Validators.min(100), Validators.max(599)]]
  });

  ngOnChanges(changes: SimpleChanges): void {
    if (!changes['monitor']) {
      return;
    }

    this.form.reset({
      name: this.monitor?.name ?? '',
      targetUrl: this.monitor?.targetUrl ?? '',
      checkIntervalSeconds: this.monitor?.checkIntervalSeconds ?? 60,
      timeoutSeconds: this.monitor?.timeoutSeconds ?? 10,
      expectedStatusCode: this.monitor?.expectedStatusCode ?? 200
    });
  }

  submit(): void {
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }

    this.save.emit(this.form.getRawValue());
  }
}
