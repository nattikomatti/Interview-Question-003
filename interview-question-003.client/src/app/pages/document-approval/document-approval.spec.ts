import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DocumentApproval } from './document-approval';

describe('DocumentApproval', () => {
  let component: DocumentApproval;
  let fixture: ComponentFixture<DocumentApproval>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DocumentApproval],
    }).compileComponents();

    fixture = TestBed.createComponent(DocumentApproval);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
