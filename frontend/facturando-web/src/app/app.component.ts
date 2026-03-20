import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  private readonly fb = inject(FormBuilder);
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:5171';

  readonly isSubmitting = signal(false);
  readonly issueResult = signal<any | null>(null);
  readonly statusResult = signal<any | null>(null);
  readonly errorMessage = signal('');
  readonly total = computed(() => {
    const value = this.items.controls.reduce((acc, group) => {
      const quantity = Number(group.get('quantity')?.value ?? 0);
      const unitPrice = Number(group.get('unitPrice')?.value ?? 0);
      const taxPercent = Number(group.get('taxPercent')?.value ?? 0);
      const subtotal = quantity * unitPrice;
      return acc + subtotal + (subtotal * taxPercent / 100);
    }, 0);

    return Number.isFinite(value) ? value.toFixed(2) : '0.00';
  });

  readonly invoiceForm = this.fb.group({
    prefix: ['SETP', [Validators.required, Validators.maxLength(4)]],
    number: ['1001', [Validators.required]],
    currency: ['COP', [Validators.required]],
    clientReference: ['cliente-demo-001', [Validators.required]],
    testSetId: [''],
    signedZipBase64: [''],
    seller: this.fb.group({
      documentType: ['31', Validators.required],
      documentNumber: ['900999888', Validators.required],
      name: ['Mi Empresa SAS', Validators.required],
      email: ['facturacion@miempresa.com', [Validators.required, Validators.email]],
      address: ['Cra 10 # 20-30', Validators.required],
      city: ['Bogota', Validators.required],
      countryCode: ['CO', Validators.required]
    }),
    buyer: this.fb.group({
      documentType: ['13', Validators.required],
      documentNumber: ['10203040', Validators.required],
      name: ['Cliente Demo', Validators.required],
      email: ['cliente@correo.com', [Validators.required, Validators.email]],
      address: ['Calle 123 # 45-67', Validators.required],
      city: ['Medellin', Validators.required],
      countryCode: ['CO', Validators.required]
    }),
    items: this.fb.array([this.createItemGroup()])
  });

  readonly statusForm = this.fb.group({
    trackId: ['', Validators.required]
  });

  get items(): FormArray {
    return this.invoiceForm.get('items') as FormArray;
  }

  addItem(): void {
    this.items.push(this.createItemGroup());
  }

  removeItem(index: number): void {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }

  async issueInvoice(): Promise<void> {
    if (this.invoiceForm.invalid) {
      this.invoiceForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.issueResult.set(null);

    try {
      const payload = this.invoiceForm.getRawValue();
      const result = await firstValueFrom(this.http.post(`${this.apiBaseUrl}/api/invoices/issue`, payload));
      this.issueResult.set(result);

      const trackId = (result as any)?.trackId as string | undefined;
      if (trackId) {
        this.statusForm.patchValue({ trackId });
      }
    } catch (error: any) {
      this.errorMessage.set(error?.error?.error ?? 'No fue posible emitir la factura.');
    } finally {
      this.isSubmitting.set(false);
    }
  }

  async getStatus(): Promise<void> {
    if (this.statusForm.invalid) {
      this.statusForm.markAllAsTouched();
      return;
    }

    this.errorMessage.set('');
    this.statusResult.set(null);

    const trackId = this.statusForm.get('trackId')?.value;
    try {
      const result = await firstValueFrom(this.http.get(`${this.apiBaseUrl}/api/invoices/status/${trackId}`));
      this.statusResult.set(result);
    } catch {
      this.errorMessage.set('No fue posible consultar el estado en la API.');
    }
  }

  private createItemGroup() {
    return this.fb.group({
      code: ['ITEM-001', Validators.required],
      description: ['Servicio profesional', Validators.required],
      quantity: [1, [Validators.required, Validators.min(0.01)]],
      unitPrice: [100000, [Validators.required, Validators.min(1)]],
      taxPercent: [19, [Validators.required, Validators.min(0)]]
    });
  }
}
