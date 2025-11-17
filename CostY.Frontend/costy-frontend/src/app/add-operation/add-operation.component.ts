import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms'
import { MainApiService } from '../services/main-api.service';
import { CategoryDto } from '../models/category';
import { AccountDto } from '../models/account';
import { CommonModule } from '@angular/common';
import { forkJoin } from 'rxjs';
import { CategoryType } from '../models/categoryType';
@Component({
  selector: 'app-add-operation',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './add-operation.component.html',
  styleUrl: './add-operation.component.css'
})
export class AddOperationComponent {
  form: FormGroup = null!;
  categories: CategoryDto[] = []
  accounts: AccountDto[] = []

  successMessage : string | undefined = '';
  errorMessage : string | undefined = '';

  CategoryType = CategoryType;

  loading = false;
  
  constructor(
    private fb: FormBuilder,
    private mainApiService : MainApiService
  )
  {
    this.form = this.fb.group({
      amount: [null, [Validators.required, Validators.min(0.01)]],
      categoryId: [null, [Validators.required]],
      accountId: [null, [Validators.required]]
    })
  }

  ngOnInit() {
    this.loading = true;
    
   this.loadData();
  }

  submit() {
    if (this.form.invalid) return;

    const operationToAdd = {
      amount: this.form.value.amount,
      categoryId: this.form.value.categoryId,
      accountId: this.form.value.accountId,
    }

    this.mainApiService.addOperation(operationToAdd).subscribe({
      next: () => {
        this.successMessage = 'Operation was successfully added';
        this.form.reset();
        this.loadData();
      },
      error: () => {
        this.errorMessage = 'Error occured during operation creation.'
      }
    })
  }

  loadData() {
    forkJoin({
    categories: this.mainApiService.getCategories(),
    accounts: this.mainApiService.getAccounts()
  }).subscribe({
    next: result => {
      this.categories = result.categories;
      this.accounts = result.accounts;
      this.loading = false;
    },
    error: err => {
      console.error('The error occured during data load.', err);
      this.loading = false;
    }
  });
  }
}
