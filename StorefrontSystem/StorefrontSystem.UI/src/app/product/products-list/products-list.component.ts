import { Component, OnInit } from '@angular/core';
import { Product } from '../../shared/models/product';
import { ProductService } from '../product.service';
import { ProductParams } from '../../shared/models/productParams';

@Component({
  selector: 'app-products-list',
  templateUrl: './products-list.component.html',
  styleUrls: ['./products-list.component.scss']
})
export class ProductsListComponent implements OnInit {
  products: Product[] = [];
  isLoading = false;
  totalCount = 0;
  productParams: ProductParams;

  constructor(private productService: ProductService) {
    this.productParams = this.productService.getProductParams();
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts() {
    this.isLoading = true;
    this.productService.getProducts().subscribe({
      next: products => {
        this.products = products.data;
        this.totalCount = products.count;
        this.isLoading = false;
      },
      error: error => {
        console.log(error);
        this.isLoading = false;
      }
    });
  }

  onPageChanged(event: any) {
    const params = this.productService.getProductParams();
    if (params.pageNumber !== event) {
      params.pageNumber = event;
      this.productService.setProductParams(params);
      this.productParams = params;
      this.loadProducts();
    }
  }

  onDeleteProduct(productId: number, productName: string) {
    if (confirm(`Are you sure you want to delete '${productName}'?`)) {
      this.productService.deleteProduct(productId).subscribe({
        next: () => {
          this.loadProducts();
        },
        error: error => {
          console.log(error);
        }
      });
    }
  }
}
