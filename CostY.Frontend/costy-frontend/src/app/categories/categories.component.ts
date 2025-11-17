import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { CategoryDto } from '../models/category';
import { CategoryType } from '../models/categoryType';
import { MainApiService } from '../services/main-api.service';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule,FormsModule, ReactiveFormsModule],
  templateUrl: './categories.component.html',
  styleUrls: ['./categories.component.css']
})
export class CategoriesComponent implements OnInit {
  categories: CategoryDto[] = [];
  selectedCategory: CategoryDto | null = null;

  loading = false;
  errorMessage: string | undefined = undefined;
  successMessage: string | undefined = undefined;

  CategoryType = CategoryType;

  editForm: FormGroup = null!;
  addForm: FormGroup = null!;

  editModal!: any;
  deleteModal!: any;
  addModal!: any;


  constructor(private mainApiService: MainApiService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.loadCategories();

    this.editForm = this.fb.group({
      name: [null, [Validators.required]],
      type: [null, [Validators.required]]
    });

    this.addForm = this.fb.group({
      name: [null, [Validators.required]],
      type: [CategoryType.Income, [Validators.required]]
    })

    this.editModal = new (window as any).bootstrap.Modal(document.getElementById('editCategoryModal'));
    this.deleteModal = new (window as any).bootstrap.Modal(document.getElementById('deleteCategoryModal'));
    this.addModal = new (window as any).bootstrap.Modal(document.getElementById('addCategoryModal'));
  }

  loadCategories(): void {
    this.loading = true;
    this.mainApiService.getCategories().subscribe({
      next: cats => {
        this.categories = cats;
        this.loading = false;
      },
      error: err => {
        this.errorMessage = 'Error occured during categories loading';
        this.loading = false;
      }
    });
  }

  openEdit(cat: CategoryDto): void {
    this.selectedCategory = { ...cat };
    this.editForm.patchValue({
      name: cat.name,
      type: cat.type
    });
    this.editModal.show();
  }

  saveEdit(): void {
    if (!this.selectedCategory || this.editForm.invalid) return;

    const updated = {
      id: this.selectedCategory.id,
      name: this.editForm.value.name,
      type: this.editForm.value.type
    };

    this.mainApiService.updateCategory(updated).subscribe({
      next: () => {
        this.loadCategories();
        this.editModal.hide();
        this.successMessage = 'Category was successfully updated.';
      },
      error: err => {
        this.errorMessage = 'Error occured during Category update.';
        this.editModal.hide();
      }
    });
  }

   openDelete(cat: CategoryDto): void {
    this.selectedCategory = cat;
    this.deleteModal.show();
  }

  confirmDelete(): void {
    if (!this.selectedCategory) return;

    this.mainApiService.deleteCategory(this.selectedCategory.id).subscribe({
      next: () => {
        this.loadCategories();
        this.deleteModal.hide();
        this.successMessage = 'Category successfully deleted.';
      },
      error: err => {
        this.errorMessage = 'Error occured during category deletion.';
        this.deleteModal.hide();
      }
    });
  }

  openAdd(): void {
    this.addForm.reset({
      name: '',
      type: CategoryType.Income
    });
    this.addModal.show();
  }

  submitCategory(): void {
    if (this.addForm.invalid) return;

    const newCategory = {
      name: this.addForm.value.name,
      type: this.addForm.value.type
    };

    this.mainApiService.addCategory(newCategory).subscribe({
      next: () => {
        this.loadCategories();
        this.addModal.hide();
        this.successMessage = 'Category was successfully added.';
      },
      error: err => this.errorMessage = 'Error occured during Category creation.'
    });
  }
}