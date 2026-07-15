import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormGroupDirective, ReactiveFormsModule, Validators } from '@angular/forms';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCardModule } from '@angular/material/card';
import { CreateInvestmentDto, Investment, UpdateInvestmentDto } from '../../../core/models/investment.model';
import { InvestmentsService } from '../../../core/services/investments.service';
import { ActivatedRoute, Router } from '@angular/router';
import { PortfolioSummary } from '../../../core/models/portfolio-summary.model';
import { PortfolioService } from '../../../core/services/portfolio.service';

import { BaseChartDirective } from 'ng2-charts';
import { ChartData } from 'chart.js';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-client-investments',
  imports: [
    CommonModule,
    ReactiveFormsModule,

    MatToolbarModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCardModule,
    BaseChartDirective
  ],
  templateUrl: './client-investments.html',
  styleUrl: './client-investments.scss',
})
export class ClientInvestments implements OnInit {
  @ViewChild('investmentFormDir') private investmentFormDirective!: FormGroupDirective;

  clientId!: string;

  //read
  investments: Investment[] = [];
  displayedColumns: string[] = [
    'assetType', 'symbol', 'units', 'averagePrice', 'currentPrice', 'positionValue', 'profitLoss', 'actions'
  ];

  //create & edit
  form!: FormGroup;
  //edit
  isEditMode = false;
  editingInvestmentId: string | null = null;

  assetType: string[] = ['Stock', 'Etf', 'Bond', 'Fund', 'Crypto'];

  //portfolio
  summary: PortfolioSummary | null = null;
  summaryLoading = false;
  summaryError: string | null = null;

  //pie chart
  pieChartData: ChartData<'pie', number[], string | string[]> = {
    labels: [],
    datasets: [{
      data: []
    }]
  };

  breakdownColumns: string[] = ['assetType', 'totalValue', 'weight'];

  //status
  loading = false;
  saving = false;
  error: string | null = null;

  constructor(
    private investmentsService: InvestmentsService,
    private portfolioService: PortfolioService,
    private router: Router,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    const idFromRoute = this.route.snapshot.paramMap.get('id');
    if (!idFromRoute) {
      this.error = "Client id is missing in the route";
      return;
    }

    this.clientId = idFromRoute;

    //form - edit & create
    this.form = this.fb.group({
      assetType: ['Stock', [Validators.required]],
      symbol: ['', [Validators.required, Validators.maxLength(50)]],
      units: [0, [Validators.required, Validators.min(0)]],
      averagePrice: [0, [Validators.required, Validators.min(0)]],
      currentPrice: [0, [Validators.required, Validators.min(0)]]
    });

    //read
    this.loadInvestments();
    //portfolio
    this.loadSummary();
  }

  loadInvestments(): void {
    this.loading = true;
    this.error = null;

    this.investmentsService.getInvestmentsByClient(this.clientId).subscribe({
      next: (data) => {
        this.investments = data;

        this.loading = false;
      },
      error: (err) => {
        console.log(err);
        this.error = "Failed to load investments";

        this.loading = false;
      }
    });
  }

  //portfolio - read
  loadSummary(): void {
    this.summaryLoading = true;
    this.summaryError = null;

    this.portfolioService.getPortfolioSummary(this.clientId).subscribe({
      next: (data) => {
        this.summary = data;
        this.updatePieChart();

        this.summaryLoading = false;
      },
      error: (err) => {
        console.log(err);
        this.summaryError = "Failed to load portfolio summary";

        this.summaryLoading = false;
      }
    });
  }

  //pie chart
  private updatePieChart(): void {
    if (!this.summary || !this.summary.assetBreakdown || this.summary.assetBreakdown.length === 0) {
      this.pieChartData = {
        labels: [],
        datasets: [{
          data: []
        }]
      };
      return;
    }

    const labels = this.summary.assetBreakdown.map(x => x.assetType);
    const data = this.summary.assetBreakdown.map(x => x.totalValue);

    this.pieChartData = {
      labels,
      datasets: [{
        data
      }]
    };
  }

  //portfolio - profit
  get profitPercent(): number {
    if (!this.summary) return 0;

    const cost = this.summary.totalValue - this.summary.totalProfitLoss;

    if (!cost || cost === 0) return 0;

    return (this.summary.totalProfitLoss / cost) * 100;
  }

  getWeight(itemValue: number, total: number): number {
    if (!total) return 0;
    return (itemValue / total) * 100;
  }

  //create & edit
  resetForm(): void {
    this.investmentFormDirective.resetForm({
      assetType: 'Stock',
      symbol: '',
      units: 0,
      averagePrice: 0,
      currentPrice: 0
    });

    this.isEditMode = false;
    this.editingInvestmentId = null;
  }

  //edit - index
  onEdit(investment: Investment): void {
    this.isEditMode = true;
    this.editingInvestmentId = investment.id;

    this.form.patchValue({
      assetType: investment.assetType,
      symbol: investment.symbol,
      units: investment.units,
      averagePrice: investment.averagePrice,
      currentPrice: investment.currentPrice
    });
  }

  //create & edit
  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.error = null;

    const value = this.form.value;

    //edit
    if (this.isEditMode && this.editingInvestmentId) {
      const dto: UpdateInvestmentDto = {
        assetType: value.assetType,
        symbol: value.symbol,
        units: value.units,
        averagePrice: value.averagePrice,
        currentPrice: value.currentPrice
      };

      this.investmentsService.updateInvestment(this.editingInvestmentId, dto).subscribe({
        next: () => {
          this.resetForm();
          this.loadInvestments();
          this.loadSummary();

          this.saving = false;
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to update investment";

          this.saving = false;
        }
      });
    }
    //create
    else {
      const dto: CreateInvestmentDto = {
        clientId: this.clientId,
        assetType: value.assetType,
        symbol: value.symbol,
        units: value.units,
        averagePrice: value.averagePrice,
        currentPrice: value.currentPrice
      }

      this.investmentsService.createInvestment(dto).subscribe({
        next: () => {
          this.resetForm();
          this.loadInvestments();
          this.loadSummary();

          this.saving = false;
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to create investment";

          this.saving = false;
        }
      });
    }
  }

  //delete
  onDelete(investment: Investment): void {
    const ref = this.dialog.open(ConfirmDialog, {
      width: "420px",
      data: {
        title: "Delete investment",
        message: `Delete ${investment.assetType} "${investment.symbol}"?`,
        confirmText: "Delete",
        cancelText: "Cancel"
      }
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;

      this.loading = true;
      this.error = null;

      this.investmentsService.deleteInvestment(investment.id).subscribe({
        next: () => {
          this.loadInvestments();
          this.loadSummary();
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to delete investment";

          this.loading = false;
        }
      });
    });

  }

  //back
  onBack(): void {
    this.router.navigate(['/clients']);
  }
}
