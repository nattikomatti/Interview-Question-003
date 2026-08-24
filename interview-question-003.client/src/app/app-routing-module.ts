import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DocumentApproval } from './pages/document-approval/document-approval';

const routes: Routes = [
  { path: '', redirectTo: 'documents', pathMatch: 'full' },
  { path: 'documents', component: DocumentApproval, title: 'IT 03-1 อนุมัติเอกสาร' },
  { path: '**', redirectTo: 'documents' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
