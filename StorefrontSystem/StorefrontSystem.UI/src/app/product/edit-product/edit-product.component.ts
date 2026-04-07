import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductAssert } from '../../shared/models/product-assert';
import { Brand } from '../../shared/models/brand';
import { Type } from '../../shared/models/type';
import { ProductService } from '../product.service';

@Component({
  selector: 'app-edit-product',
  templateUrl: './edit-product.component.html',
  styleUrls: ['./edit-product.component.scss']
})
export class EditProductComponent implements OnInit {
  isSaving = false;
  productId?: number;
  brands: Brand[] = [];
  types: Type[] = [];

  productForm = this.fb.group({
    id: this.fb.nonNullable.control(0),
    name: this.fb.nonNullable.control('', Validators.required),
    description: this.fb.nonNullable.control(''),
    price: this.fb.nonNullable.control(0, [Validators.required, Validators.min(0.01)]),
    pictureUrl: this.fb.nonNullable.control('', Validators.required),
    productTypeId: this.fb.control<number | null>(null, Validators.required),
    productBrandId: this.fb.control<number | null>(null, Validators.required)
  });

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadLookupData();

    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;

    this.productId = +id;
    this.productService.getProduct(this.productId).subscribe({
      next: product => this.productForm.patchValue(product),
      error: error => console.log(error)
    });
  }

  loadLookupData() {
    this.productService.getBrands().subscribe({
      next: brands => this.brands = brands,
      error: error => console.log(error)
    });

    this.productService.getTypes().subscribe({
      next: types => this.types = types,
      error: error => console.log(error)
    });
  }

  getFieldError(fieldName: string): string {
    const field = this.productForm.get(fieldName);
    if (!field || !field.errors || !field.touched) return '';

    if (field.errors['required']) return `${this.getFieldLabel(fieldName)} is required`;
    if (field.errors['min']) return `${this.getFieldLabel(fieldName)} must be at least ${field.errors['min'].min}`;
    return '';
  }

  getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      'name': 'Product name',
      'description': 'Description',
      'price': 'Price',
      'pictureUrl': 'Picture URL',
      'productBrandId': 'Brand',
      'productTypeId': 'Type'
    };
    return labels[fieldName] || fieldName;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.productForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  isFieldValid(fieldName: string): boolean {
    const field = this.productForm.get(fieldName);
    return !!(field && field.valid && field.touched);
  }

  onSubmit() {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    const formValue = this.productForm.getRawValue();
    const product = new ProductAssert();
    product.id = formValue.id;
    product.name = formValue.name;
    product.description = formValue.description;
    product.price = formValue.price;
    product.pictureUrl = formValue.pictureUrl;
    product.productBrandId = formValue.productBrandId!;
    product.productTypeId = formValue.productTypeId!;

    const request$ = this.productId
      ? this.productService.updateProduct(product)
      : this.productService.createProduct(product);

    request$.subscribe({
      next: () => {
        this.isSaving = false;
        this.router.navigateByUrl('/products');
      },
      error: error => {
        console.log(error);
        this.isSaving = false;
      }
    });
  }
}
