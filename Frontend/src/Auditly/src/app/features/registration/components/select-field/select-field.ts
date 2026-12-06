import { ChangeDetectionStrategy, Component, input, model, output } from '@angular/core';
import { Icon } from '../../../../shared/icon/icon';
import { SelectOption } from '../../models/registration.models';

@Component({
  selector: 'app-select-field',
  imports: [Icon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './select-field.html',
  styleUrls: ['../../../auth/components/input-field/input-field.css', './select-field.css'],
})
export class SelectField {
  readonly fieldId = input.required<string>();
  readonly label = input.required<string>();
  readonly options = input.required<readonly SelectOption[]>();
  readonly placeholder = input<string>('');
  readonly error = input<string | null>(null);

  readonly value = model<string>('');
  readonly blurred = output<void>();

  protected onChange(event: Event): void {
    this.value.set((event.target as HTMLSelectElement).value);
  }
}
