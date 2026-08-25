import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';


import { DOCUMENT_STATUS, DocumentListItem } from '../../models/approval-document.model/approval-document.model-module';
import { DocumentService } from '../../services/document.service';

type ModalMode = 'approve' | 'reject' | null;

@Component({
  selector: 'app-document-approval',
  standalone: false,
  templateUrl: './document-approval.html',
  styleUrl: './document-approval.css',
})
export class DocumentApproval implements OnInit {
  private readonly documentService = inject(DocumentService);
  private readonly cdr = inject(ChangeDetectorRef);
  readonly status = DOCUMENT_STATUS;

  documents: DocumentListItem[] = [];
  selectedIds = new Set<number>();

  loading = false;
  saving = false;
  modalMode: ModalMode = null;
  alertMessage = '';
  alertType: 'success' | 'error' = 'success';

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.loading = true;
    this.documentService.getDocuments().subscribe({
      next: documents => {
        console.log('>>> ได้ข้อมูล', documents.length);

        this.documents = documents;
        this.selectedIds.clear();
        this.loading = false;

        this.cdr.markForCheck();
      },
      error: (err: any) => {
        console.log('>>> error', err);
        this.loading = false;
        this.showAlert('โหลดข้อมูลไม่สำเร็จ กรุณาลองใหม่อีกครั้ง', 'error');
        this.cdr.markForCheck();
      }
    });
  }

  get selectableDocuments(): DocumentListItem[] {
    return this.documents.filter(d => d.canApprove);
  }

  get allSelected(): boolean {
    const selectable = this.selectableDocuments;
    return selectable.length > 0 && selectable.every(d => this.selectedIds.has(d.documentId));
  }

  get selectedCount(): number {
    return this.selectedIds.size;
  }

  isSelected(documentId: number): boolean {
    return this.selectedIds.has(documentId);
  }

  toggleRow(document: DocumentListItem): void {
    if (!document.canApprove) {
      return;
    }

    if (this.selectedIds.has(document.documentId)) {
      this.selectedIds.delete(document.documentId);
    } else {
      this.selectedIds.add(document.documentId);
    }
  }

  toggleAll(): void {
    if (this.allSelected) {
      this.selectedIds.clear();
      return;
    }

    this.selectableDocuments.forEach(d => this.selectedIds.add(d.documentId));
  }

  openModal(mode: Exclude<ModalMode, null>): void {
    if (this.selectedIds.size === 0) {
      this.showAlert('กรุณาเลือกรายการที่ต้องการทำรายการอย่างน้อย 1 รายการ', 'error');
      return;
    }

    this.alertMessage = '';
    this.modalMode = mode;
  }

  closeModal(): void {
    this.modalMode = null;
  }

  onConfirm(reason: string): void {
    const mode = this.modalMode;
    if (!mode) {
      return;
    }

    const request = { documentIds: [...this.selectedIds], reason };
    const call$ =
      mode === 'approve'
        ? this.documentService.approve(request)
        : this.documentService.reject(request);

    this.saving = true;
    call$.subscribe({
      next: result => {
        this.saving = false;
        this.modalMode = null;
        this.loadDocuments();
        this.showAlert(result.message, 'success');
        this.cdr.markForCheck();
      },
      error: err => {
        this.saving = false;
        this.modalMode = null;
        this.showAlert(err?.error?.message ?? 'บันทึกข้อมูลไม่สำเร็จ', 'error');
        this.loadDocuments();
        this.cdr.markForCheck();
      }
    });
  }

  private showAlert(message: string, type: 'success' | 'error'): void {
    this.alertMessage = message;
    this.alertType = type;
  }
}
