import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Product } from '../shared/models/product';
import { Brand } from '../shared/models/brand';
import { Type } from '../shared/models/type';
import { ProductAssert } from '../shared/models/product-assert';
import { Pagination } from '../shared/models/pagination';
import { ProductParams } from '../shared/models/productParams';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  baseUrl = environment.apiUrl;
  productParams = new ProductParams();

  constructor(private http: HttpClient) { }

  getProducts() {
    let params = new HttpParams();
    params = params.append('pageIndex', this.productParams.pageNumber);
    params = params.append('pageSize', this.productParams.pageSize);

    return this.http.get<Pagination<Product[]>>(this.baseUrl + 'products', { params });
  }

  setProductParams(params: ProductParams) {
    this.productParams = params;
  }

  getProductParams() {
    return this.productParams;
  }

  getProduct(id: number) {
    return this.http.get<Product>(this.baseUrl + 'products/' + id);
  }

  getBrands() {
    return this.http.get<Brand[]>(this.baseUrl + 'products/brands');
  }

  getTypes() {
    return this.http.get<Type[]>(this.baseUrl + 'products/types');
  }

  createProduct(product: ProductAssert) {
    return this.http.post<Product>(this.baseUrl + 'products', product);
  }

  updateProduct(product: ProductAssert) {
    return this.http.put<Product>(this.baseUrl + 'products/' + product.id, product);
  }

  deleteProduct(id: number) {
    return this.http.delete(this.baseUrl + 'products/' + id);
  }
}
