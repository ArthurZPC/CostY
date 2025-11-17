import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { delay, Observable } from 'rxjs';
import { OperationDto } from '../models/operation';
import { CategoryType } from '../models/categoryType';
import { AccountDto } from '../models/account';
import { CategoryDto } from '../models/category';

@Injectable({
  providedIn: 'root'
})
export class MainApiService {
  private baseUrl = import.meta.env.NG_APP_MAIN_SERVICE_URL;
  
  constructor(private httpClient: HttpClient) {}

  getOperationsByCategoryType(type: CategoryType): Observable<OperationDto[]> {
    return this.httpClient.get<OperationDto[]>(`${this.baseUrl}/Operation/GetOperationsByCategoryType/${type}`);
  }

  getCategories(): Observable<CategoryDto[]> {
    return this.httpClient.get<CategoryDto[]>(`${this.baseUrl}/Category/GetAllCategories`);
  }
  
  addCategory(category: {name: string, type: CategoryType }) : Observable<void> {
    category.type = Number(category.type)
    return this.httpClient.post<void>(`${this.baseUrl}/Category/Create`, category)
  }

  updateCategory(category: {id: number, name: string, type: CategoryType }) : Observable<void> {
      category.type = Number(category.type);
      return this.httpClient.patch<void>(`${this.baseUrl}/Category/Update`, category);
  }

  deleteCategory(id: number) : Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/Category/Delete/${id}`);
  }

  getAccounts(): Observable<AccountDto[]> {
    return this.httpClient.get<AccountDto[]>(`${this.baseUrl}/Account/GetAllAccounts`);
  }

  addAccount(account: {name: string, balance: number}): Observable<void> {
    return this.httpClient.post<void>(`${this.baseUrl}/Account/Create`, account);
  }

  updateAccount(account: {id: number, name: string, balance: number }): Observable<void> {
    return this.httpClient.patch<void>(`${this.baseUrl}/Account/Update`, account);
  }

  deleteAccount(id: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/Account/Delete/${id}`);
  }

  addOperation(operation: { amount: number, categoryId: number, accountId: number }) : Observable<void> {
    return this.httpClient.post<void>(`${this.baseUrl}/Operation/Create`, operation);
  }

  updateOperation(operation: {id: string, amount: number, categoryId: number, accountId: number}) : Observable<void> {
    return this.httpClient.patch<void>(`${this.baseUrl}/Operation/Update`, operation);
  }

  deleteOperation(id: string): Observable<void>
  {
    return this.httpClient.delete<void>(`${this.baseUrl}/Operation/Delete/${id}`)
  }
}
