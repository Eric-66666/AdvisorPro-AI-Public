import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientInvestments } from './client-investments';

describe('ClientInvestments', () => {
  let component: ClientInvestments;
  let fixture: ComponentFixture<ClientInvestments>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClientInvestments]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClientInvestments);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
