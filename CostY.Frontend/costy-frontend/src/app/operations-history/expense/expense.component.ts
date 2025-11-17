import { Component } from '@angular/core';
import { OperationsListComponent } from '../operations-list/operations-list.component';
import { OperationDto } from '../../models/operation';

@Component({
  selector: 'app-expense',
  imports: [OperationsListComponent],
  templateUrl: './expense.component.html',
  styleUrl: './expense.component.css'
})
export class ExpenseComponent {
  data: OperationDto[] = []
}
