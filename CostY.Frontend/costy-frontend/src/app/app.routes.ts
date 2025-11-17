import { Routes } from '@angular/router';
import { OperationsHistoryComponent } from './operations-history/operations-history.component';
import { AccountsComponent } from './accounts/accounts.component';
import { AddOperationComponent } from './add-operation/add-operation.component';
import { AiOperationComponent } from './ai-operation/ai-operation.component';
import { CategoriesComponent } from './categories/categories.component';
import { IncomeComponent } from './operations-history/income/income.component';
import { ExpenseComponent } from './operations-history/expense/expense.component';

export const routes: Routes = [
    { 
        path: 'operations-history', 
        component: OperationsHistoryComponent,
        children: [
            { path: 'income', component: IncomeComponent },
            { path: 'expense', component: ExpenseComponent },
            { path: '', redirectTo: 'income', pathMatch: 'full' }
        ]
    },
    { path: 'accounts', component: AccountsComponent },
    { path: 'categories', component: CategoriesComponent },
    { path: 'add-operation', component: AddOperationComponent },
    { path: 'ai-operation', component: AiOperationComponent },
    { path: '', redirectTo: 'operations-history', pathMatch: 'full' },
    { path: '**', redirectTo: 'operations-history' }
];
