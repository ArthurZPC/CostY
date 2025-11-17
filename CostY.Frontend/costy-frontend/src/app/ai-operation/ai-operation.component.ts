import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryType } from '../models/categoryType';
import { AiApiService } from '../services/ai-api.service';
import { MainApiService } from '../services/main-api.service';
import { CategoryDto } from '../models/category';
import { AccountDto } from '../models/account';
import { forkJoin } from 'rxjs';
import { VoiceRecorderService } from '../services/voice-recorder.service';

@Component({
  selector: 'app-ai-operation',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './ai-operation.component.html',
  styleUrl: './ai-operation.component.css'
})
export class AiOperationComponent {
  aiForm: FormGroup = null!;
  resultForm: FormGroup = null!;
  loading = false;
  recording = false;
  successMessage: string | undefined = undefined;
  errorMessage: string | undefined = undefined;

  categories: CategoryDto[] = [];
  accounts: AccountDto[] = [];


  CategoryType = CategoryType;

  constructor(
    private fb: FormBuilder,
    private aiService: AiApiService,
    private mainApiService: MainApiService,
    private voiceRecorderService: VoiceRecorderService,
  ) {
    this.loadData();

    this.aiForm = this.fb.group({
      description: ['', [Validators.required]]
    });

    this.resultForm = this.fb.group({
      amount: [0, [Validators.required, Validators.min(0.01)]],
      categoryId: [0, [Validators.required]],
      accountId: [0, [Validators.required]],
      categoryType: [null, [Validators.required]]
    });
  }

  ngOnDestroy() {
    this.stopRecording(true);
  }


  parseOperation(): void {
    if (this.aiForm.invalid) return;

    this.loading = true;
    this.resultForm.reset();
    
    this.aiService.parseText(this.aiForm.value.description).subscribe({
      next: result => {
        const formattedResult: any = { ...result };
        formattedResult.categoryType = CategoryType[formattedResult.categoryType as keyof typeof CategoryType];
        this.resultForm.patchValue(formattedResult);
        this.loading = false;
        this.successMessage = 'AI recognized the operation. Please verify the results';
      },
      error: () => {
        this.loading = false;
        this.errorMessage = 'An error occured during AI recognition the operation';
      }
    });
  }

  async startRecording() {
    await this.voiceRecorderService.start();
    this.recording = true;
  }

  async stopRecording(interupt: boolean = false) {
    const wavBlob = this.voiceRecorderService.stop();
    this.recording = false;

    if (interupt) { return; }

    this.aiService.parseVoice(wavBlob).subscribe({
      next: (data) => {
        if (data.success && data.parsedText) {
          this.aiForm.patchValue({ description: data.parsedText });
          this.successMessage = "Successfully recognized voice."
        } else {
          this.errorMessage = "Voice is not recognized. Please try again."
        }
      },
      error: (err) => {
        this.errorMessage = 'Voice recognition is currently unavailable'
      }
    });
  }

  saveOperation(): void {
    if (this.resultForm.invalid) {
      return;
    }

    this.mainApiService.addOperation(this.resultForm.value).subscribe({
      next: () => {
        this.successMessage = 'Operation was added successfully.';
        this.resultForm.reset();
      },
      error: () => {
        this.errorMessage = 'The error occured during operation creation.';
      }
    });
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
        this.errorMessage = 'The error occured during data load.';
        this.loading = false;
      }
    });
  }
}

