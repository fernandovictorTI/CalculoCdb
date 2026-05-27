import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-cdb-error',
  standalone: true,
  imports: [],
  templateUrl: './cdb-error.component.html',
  styleUrl: './cdb-error.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CdbErrorComponent {
  @Input() message: string | null = null;
  @Output() closeEvent = new EventEmitter<void>();

  onClose(): void {
    this.closeEvent.emit();
  }
}
