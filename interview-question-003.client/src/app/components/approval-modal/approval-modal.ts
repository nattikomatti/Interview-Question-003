import { Component, EventEmitter, Input, Output } from '@angular/core';

 
@Component({
  selector: 'app-approval-modal',
  standalone: false,
  templateUrl: './approval-modal.html',
  styleUrl: './approval-modal.css'
})
export class ApprovalModal {
  
  @Input() title = '';

  
  @Input() confirmText = '';

  
  @Input() confirmVariant: 'primary' | 'danger' = 'primary';

  
  @Input() saving = false;

  @Output() confirmed = new EventEmitter<string>();
  @Output() cancelled = new EventEmitter<void>();

  reason = '';
  showError = false;

  get confirmLabel(): string {
    return this.saving ? 'กำลังบันทึก...' : this.confirmText;
  }

  onConfirm(): void {
    if (!this.reason.trim()) {
      this.showError = true;
      return;
    }

    this.showError = false;
    this.confirmed.emit(this.reason.trim());
  }

  onCancel(): void {
    this.cancelled.emit();
  }

  onReasonChange(): void {
    if (this.showError && this.reason.trim()) {
      this.showError = false;
    }
  }
}
