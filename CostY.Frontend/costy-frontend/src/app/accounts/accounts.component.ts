import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { MainApiService } from '../services/main-api.service';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AccountDto } from '../models/account';

@Component({
  selector: 'app-accounts',
  standalone: true,
  imports: [CommonModule,FormsModule, ReactiveFormsModule],
  templateUrl: './accounts.component.html',
  styleUrls: ['./accounts.component.css']
})
export class AccountsComponent implements OnInit {
  accounts: AccountDto[] = [];
  selectedAccount: AccountDto | null = null;

  loading = false;
  errorMessage: string | undefined = undefined;
  successMessage: string | undefined = undefined;

  editForm: FormGroup = null!;
  addForm: FormGroup = null!;

  editModal!: any;
  deleteModal!: any;
  addModal!: any;


  constructor(private mainApiService: MainApiService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadAccounts();

    this.editForm = this.fb.group({
      name: [null, [Validators.required]],
      balance: [0, [Validators.required]]
    });

    this.addForm = this.fb.group({
      name: [null, [Validators.required]],
      balance: [0, [Validators.required]]
    })

    this.editModal = new (window as any).bootstrap.Modal(document.getElementById('editAccountModal'));
    this.deleteModal = new (window as any).bootstrap.Modal(document.getElementById('deleteAccountModal'));
    this.addModal = new (window as any).bootstrap.Modal(document.getElementById('addAccountModal'));
  }

  loadAccounts(): void {
    this.loading = true;
    this.mainApiService.getAccounts().subscribe({
      next: accs => {
        this.accounts = accs;
        this.loading = false;
      },
      error: err => {
        this.errorMessage = 'Error occured during accounts loading';
        this.loading = false;
      }
    });
  }

  openEdit(acc: AccountDto): void {
    this.selectedAccount = { ...acc };
    this.editForm.patchValue({
      name: acc.name,
      balance: acc.balance
    });
    this.editModal.show();
  }

  saveEdit(): void {
    if (!this.selectedAccount || this.editForm.invalid) return;

    const updated = {
      id: this.selectedAccount.id,
      name: this.editForm.value.name,
      balance: this.editForm.value.balance
    };

    this.mainApiService.updateAccount(updated).subscribe({
      next: () => {
        this.loadAccounts();
        this.editModal.hide();
        this.successMessage = 'Account was successfully updated.';
      },
      error: err => {
        this.errorMessage = 'Error occured during Account update.';
        this.editModal.hide();
      }
    });
  }

   openDelete(acc: AccountDto): void {
    this.selectedAccount = acc;
    this.deleteModal.show();
  }

  confirmDelete(): void {
    if (!this.selectedAccount) return;

    this.mainApiService.deleteAccount(this.selectedAccount.id).subscribe({
      next: () => {
        this.loadAccounts();
        this.deleteModal.hide();
        this.successMessage = 'Account successfully deleted.';
      },
      error: err => {
        this.errorMessage = 'Error occured during Account deletion.';
        this.deleteModal.hide();
      }
    });
  }

  openAdd(): void {
    this.addForm.reset({
      name: '',
      balance: 0,
    });
    this.addModal.show();
  }

  submitAccount(): void {
    if (this.addForm.invalid) return;

    const newAccount = {
      name: this.addForm.value.name,
      balance: this.addForm.value.balance
    };

    this.mainApiService.addAccount(newAccount).subscribe({
      next: () => {
        this.loadAccounts();
        this.addModal.hide();
        this.successMessage = 'Account was successfully added.';
      },
      error: err => this.errorMessage = 'Error occured during Account creation.'
    });
  }
}