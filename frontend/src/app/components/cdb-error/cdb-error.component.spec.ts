import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CdbErrorComponent } from './cdb-error.component';

describe('CdbErrorComponent', () => {
  let component: CdbErrorComponent;
  let fixture: ComponentFixture<CdbErrorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CdbErrorComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(CdbErrorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should not render error when message is null', () => {
    fixture.componentRef.setInput('message', null);
    fixture.detectChanges();

    const errorContainer = fixture.nativeElement.querySelector('.error-container');
    expect(errorContainer).toBeFalsy();
  });

  it('should render error when message is provided', () => {
    fixture.componentRef.setInput('message', 'Test error message');
    fixture.detectChanges();

    const errorContainer = fixture.nativeElement.querySelector('.error-container');
    expect(errorContainer).toBeTruthy();
  });

  it('should display error message', () => {
    fixture.componentRef.setInput('message', 'Connection failed');
    fixture.detectChanges();

    const errorMessage = fixture.nativeElement.querySelector('.error-message');
    expect(errorMessage?.textContent).toContain('Connection failed');
  });

  it('should emit close event when close button clicked', () => {
    vi.spyOn(component.closeEvent, 'emit');

    fixture.componentRef.setInput('message', 'Test error');
    fixture.detectChanges();

    const closeButton = fixture.nativeElement.querySelector('.error-close');
    closeButton.click();

    expect(component.closeEvent.emit).toHaveBeenCalled();
  });

  it('should call onClose method', () => {
    vi.spyOn(component.closeEvent, 'emit');
    component.onClose();
    expect(component.closeEvent.emit).toHaveBeenCalled();
  });
});
