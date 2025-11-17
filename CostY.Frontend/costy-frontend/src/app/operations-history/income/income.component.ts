import { Component } from '@angular/core';
import { OperationsListComponent } from '../operations-list/operations-list.component';
import { OperationDto } from '../../models/operation';

@Component({
  selector: 'app-income',
  imports: [OperationsListComponent],
  templateUrl: './income.component.html',
  styleUrl: './income.component.css'
})
export class IncomeComponent {
  data: OperationDto[] = []
}
