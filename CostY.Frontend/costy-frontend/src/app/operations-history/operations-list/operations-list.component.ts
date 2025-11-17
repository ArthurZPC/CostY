import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, ElementRef, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { OperationDto } from '../../models/operation';
import { Chart, registerables } from 'chart.js';
import { MainApiService } from '../../services/main-api.service';
import { ActivatedRoute } from '@angular/router';
import { CategoryType } from '../../models/categoryType';
import { AccountDto } from '../../models/account';
import { EventsService } from '../../services/events.service';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryDto } from '../../models/category';
import { forkJoin } from 'rxjs';

Chart.register(...registerables);

@Component({
  selector: 'app-operations-list',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './operations-list.component.html',
  styleUrl: './operations-list.component.css'
})
export class OperationsListComponent implements OnInit, OnDestroy {
  @Input() data: OperationDto[] = [];

  @Input() title: string = '';
  @Input() type: CategoryType = CategoryType.Income;

  @ViewChild('operationsChart') chartRef!: ElementRef<HTMLCanvasElement>;

  categories: CategoryDto[] = [];
  accounts: AccountDto[] = [];

  selectedOp: OperationDto | null = null;

  chart : any;
  loading = false;

  errorMessage : string | undefined = '';
  successMessage : string | undefined = '';

  editModal!: any;
  deleteModal!: any;

  CategoryType = CategoryType;

  editForm: FormGroup = null!;

  constructor(
    private route: ActivatedRoute,
    private mainApiService: MainApiService,
    private eventsService: EventsService,
    private fb: FormBuilder
  ) {}

  ngOnInit() {
    this.route.data.subscribe(d => {
      this.loadOperations();
      this.loadData();
    })

    this.editModal = new (window as any).bootstrap.Modal(document.getElementById('editModal'));
    this.deleteModal = new (window as any).bootstrap.Modal(document.getElementById('deleteModal'))

    this.editForm = this.fb.group({
      amount: [null, [Validators.required, Validators.min(0.01)]],
      categoryId: [null, [Validators.required]],
      accountId: [null, [Validators.required]],
    });
  }

  ngOnDestroy(): void {
    if (this.chart)
    {
      this.chart.destroy();
    }
  }

  openEdit(op: OperationDto) {
    this.selectedOp = { ...op };
    this.editForm.patchValue({
      amount: op.amount,
      categoryId: op.category.id,
      accountId: op.account.id,
    });
    this.editModal.show();
  }

  openDelete(op: OperationDto) {
    this.selectedOp = op;
    this.deleteModal.show();
  }

  confirmDelete(id: string | undefined) {
    if (!id) return;

    this.mainApiService.deleteOperation(id).subscribe({
      next: () => {
        this.loadOperations();
        this.loadData();
        this.deleteModal.hide();
        this.eventsService.notifyOperationsChanged();
        this.renderChart();
        this.successMessage = "Operation was deleted successfully.";
      },
      error: err => {
        this.errorMessage = "Error occured during operation delete.";
        this.deleteModal.hide();
      }
    })
  }

  saveEdit(): void {
    if (!this.selectedOp || this.editForm.invalid) return;

    const updated = {
      id: this.selectedOp.id,
      amount: this.editForm.value.amount,
      categoryId: this.editForm.value.categoryId,
      accountId: this.editForm.value.accountId,
    };

    this.mainApiService.updateOperation(updated).subscribe({
      next: () => {
        this.loadOperations();
        this.loadData();
        this.eventsService.notifyOperationsChanged();
        this.editModal.hide();
        this.renderChart();
        this.successMessage = "Operation was successfully updated."
      },
      error: err => this.errorMessage = "Operation update failed."
    });
  }

  loadOperations() {
    this.loading = true;
    this.mainApiService.getOperationsByCategoryType(this.type).subscribe({
      next: ops => {
        this.data = ops;
        this.loading = false;
        setTimeout(() => this.renderChart(), 20);
      },
      error: err => {
        this.loading = false;
        this.renderChart();
      }
    })
  }

  loadData() {
    this.loading = true;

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
          this.errorMessage = "Failed to load necessary data."
          this.loading = false;
        }
      });
  }

  renderChart() {
    if (this.chart)
    {
      this.chart.destroy();
    }

    const canvas = this.chartRef?.nativeElement;

    if (!canvas) return;

    const labels = this.data.map(x => x.category.name);
    const values = this.data.map(x => x.amount);

    this.chart = new Chart(canvas, {
      type: 'pie',
      data: {
        labels: labels,
        datasets: [{
          data: values,
        }]
      },
      options: {
        plugins: {
          legend: {
            position: 'bottom'
          }
        }
      }
    })
  }
}
