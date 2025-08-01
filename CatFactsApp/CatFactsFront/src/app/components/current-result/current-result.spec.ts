import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CurrentResult } from './current-result';

describe('CurrentResult', () => {
  let component: CurrentResult;
  let fixture: ComponentFixture<CurrentResult>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CurrentResult]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CurrentResult);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
