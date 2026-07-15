import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

//Angular Material
import { MatTableModule } from '@angular/material/table';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ClientListItem } from '../../../core/models/client.model';
import { ClientsService } from '../../../core/services/clients.service';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { ConfirmDialog } from '../../../shared/confirm-dialog/confirm-dialog';


@Component({
  selector: 'app-clients-list',
  imports: [
    CommonModule,
    MatTableModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './clients-list.html',
  styleUrl: './clients-list.scss',
})
export class ClientsList implements OnInit {
  displayedColumns: string[] = ['name', 'email', 'phone', 'riskLevel', 'createdAt', 'actions'];
  clients: ClientListItem[] = [];
  loading = false;
  error: string | null = null;


  constructor(
    private clientsService: ClientsService,
    private router: Router,
    private dialog: MatDialog
  ) { }


  loadClients(): void {
    this.loading = true;
    this.error = null;

    this.clientsService.getClients().subscribe({
      next: (data) => {
        this.clients = data;
        this.loading = false;
      },
      error: (err) => {
        console.log(err);
        this.error = "Failed to load clients";
        this.loading = false;
      }
    });
  }

  ngOnInit(): void {
    this.loadClients();
  }

  onCreate(): void {
    this.router.navigate(['/clients/new']);
  }

  onView(client: ClientListItem): void {
    this.router.navigate(['/clients', client.id]);
  }

  onDelete(client: ClientListItem): void {
    const ref = this.dialog.open(ConfirmDialog, {
      width: "420px",
      data: {
        title: "Delete client",
        message: `Delete client "${client.name}"? This action cannot be undone`,
        confirmText: "Delete",
        cancelText: "Cancel"
      }
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;

      this.loading = true;
      this.error = null;

      this.clientsService.deleteClient(client.id).subscribe({
        next: () => {
          this.loadClients();
        },
        error: (err) => {
          console.log(err);
          this.error = "Failed to delete client";

          this.loading = false;
        }
      });

    });
  }

  onInvestments(client: ClientListItem): void {
    this.router.navigate(['/clients', client.id, 'investments']);
  }
}
