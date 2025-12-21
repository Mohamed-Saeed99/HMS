import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MainSettingsMainComponent } from './main-settings-main.component';

describe('MainSettingsMainComponent', () => {
  let component: MainSettingsMainComponent;
  let fixture: ComponentFixture<MainSettingsMainComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [MainSettingsMainComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(MainSettingsMainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
