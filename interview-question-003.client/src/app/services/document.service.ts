import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApprovalRequest, ApprovalResult, DocumentListItem } from '../models/approval-document.model/approval-document.model-module';

@Injectable({ providedIn: 'root' })
export class DocumentService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/documents';

  getDocuments(): Observable<DocumentListItem[]> {
    return this.http.get<DocumentListItem[]>(this.baseUrl);
  }

  approve(request: ApprovalRequest): Observable<ApprovalResult> {
    return this.http.post<ApprovalResult>(`${this.baseUrl}/approve`, request);
  }

  reject(request: ApprovalRequest): Observable<ApprovalResult> {
    return this.http.post<ApprovalResult>(`${this.baseUrl}/reject`, request);
  }
}
