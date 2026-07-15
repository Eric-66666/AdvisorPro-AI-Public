import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

//form
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ClientsService } from '../../../core/services/clients.service';
import { CreateClientDto, UpdateClientDto } from '../../../core/models/client.model';
import { AiService } from '../../../core/services/ai.service';
import { AiClientSummaryResponse } from '../../../core/models/ai-summary.model';
import { AiRagDocumentIngestResponse, AiRagQueryResponse } from '../../../core/models/ai-rag.model';
import { finalize } from 'rxjs';

//Angular Material
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';



@Component({
  selector: 'app-client-form',
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './client-form.html',
  styleUrl: './client-form.scss',
})
export class ClientForm implements OnInit {
  form!: FormGroup;

  //edit
  isEditMode = false;
  clientId: string | null = null;

  loading = false;
  saving = false;
  error: string | null = null;

  aiSummary: AiClientSummaryResponse | null = null;
  aiLoading = false;
  aiError: string | null = null;

  ragSourceTitle = '';
  ragDocumentText = '';
  ragIngestLoading = false;
  ragIngestError: string | null = null;
  ragIngestResult: AiRagDocumentIngestResponse | null = null;

  ragQuestion = '';
  ragQueryLoading = false;
  ragQueryError: string | null = null;
  ragAnswer: AiRagQueryResponse | null = null;

  riskLevel = ['Conservative', 'Balanced', 'Aggressive'];


  constructor(
    private clientsService: ClientsService,
    private aiService: AiService,
    private fb: FormBuilder,
    private router: Router,
    private route: ActivatedRoute
  ) { }


  ngOnInit(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      email: ['', [Validators.required, Validators.maxLength(200), Validators.email]],
      phone: ['', [Validators.maxLength(50)]],
      riskLevel: ['Balanced', [Validators.required]],
      investmentPreferences: ['', [Validators.maxLength(1000)]]
    });

    //edit
    this.clientId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.clientId;

    if (this.isEditMode && this.clientId) {
      this.loadClient(this.clientId);
    }
  }

  loadClient(clientId: string): void {
    this.loading = true;
    this.error = null;

    this.clientsService.getClientById(clientId).subscribe({
      next: (client) => {
        this.form.patchValue({
          name: client.name,
          email: client.email,
          phone: client.phone,
          riskLevel: client.riskLevel,
          investmentPreferences: client.investmentPreferences
        });

        this.loading = false;
      },
      error: (err) => {
        console.log(err);
        this.error = "Failed to load client";

        this.loading = false;
      }
    });
  }

  //edit & create
  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.error = null;

    const formValue = this.form.value;

    //edit
    if (this.isEditMode && this.clientId) {
      const dto: UpdateClientDto = {
        name: formValue.name,
        email: formValue.email,
        phone: formValue.phone,
        riskLevel: formValue.riskLevel,
        investmentPreferences: formValue.investmentPreferences
      };

      this.clientsService.updateClient(this.clientId, dto).subscribe({
        next: () => {
          this.saving = false;

          this.router.navigate(['/clients']);
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to update client";

          this.saving = false;
        }
      });
    }
    //create
    else {

      const dto: CreateClientDto = {
        name: formValue.name,
        email: formValue.email,
        phone: formValue.phone,
        riskLevel: formValue.riskLevel,
        investmentPreferences: formValue.investmentPreferences
      };

      this.clientsService.createClient(dto).subscribe({
        next: () => {
          this.saving = false;

          this.router.navigate(['/clients']);
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to create client";

          this.saving = false;
        }
      });
    }
  }


  onCancel(): void {
    this.router.navigate(['/clients']);
  }

  onGenerateAiSummary(): void {
    if (!this.clientId) {
      return;
    }

    this.aiError = null;
    this.aiLoading = true;

    this.aiService.generateClientSummary(this.clientId).pipe(
      finalize(() => {
        this.aiLoading = false;
      })
    ).subscribe({
      next: (summary) => {
        this.aiSummary = summary;
      },
      error: (err) => {
        console.log(err);
        this.aiError = "Failed to generate AI summary. Please try again.";
      }
    });
  }

  onIngestRagDocument(): void {
    if (!this.clientId) {
      return;
    }

    if (!this.ragSourceTitle.trim()) {
      this.ragIngestError = "Document title is required.";
      return;
    }

    if (!this.ragDocumentText.trim()) {
      this.ragIngestError = "Document text is required.";
      return;
    }

    this.ragIngestError = null;
    this.ragIngestResult = null;
    this.ragIngestLoading = true;

    this.aiService.ingestRagDocument(this.clientId, {
      sourceTitle: this.ragSourceTitle.trim(),
      text: this.ragDocumentText.trim()
    }).pipe(
      finalize(() => {
        this.ragIngestLoading = false;
      })
    ).subscribe({
      next: (result) => {
        this.ragIngestResult = result;
      },
      error: (err) => {
        console.log(err);
        this.ragIngestError = "Failed to ingest document. Please try again.";
      }
    });
  }

  onAskRagQuestion(): void {
    if (!this.clientId) {
      return;
    }

    if (!this.ragQuestion.trim()) {
      this.ragQueryError = "Question is required.";
      return;
    }

    this.ragQueryError = null;
    this.ragAnswer = null;
    this.ragQueryLoading = true;

    this.aiService.queryRag(this.clientId, {
      question: this.ragQuestion.trim(),
      topK: 4
    }).pipe(
      finalize(() => {
        this.ragQueryLoading = false;
      })
    ).subscribe({
      next: (answer) => {
        this.ragAnswer = answer;
      },
      error: (err) => {
        console.log(err);
        this.ragQueryError = "Failed to answer from documents. Please try again.";
      }
    });
  }
}
