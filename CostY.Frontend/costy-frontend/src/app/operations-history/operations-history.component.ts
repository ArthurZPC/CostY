import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink, RouterLinkActive, RouterOutlet } from "@angular/router";
import { MainApiService } from '../services/main-api.service';
import { AccountDto } from '../models/account';
import { CommonModule } from '@angular/common';
import { EventsService } from '../services/events.service';

@Component({
  selector: 'app-operations-history',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, CommonModule],
  templateUrl: './operations-history.component.html',
  styleUrl: './operations-history.component.css'
})
export class OperationsHistoryComponent {
  accounts : AccountDto[] = [];

  constructor(
    private route: ActivatedRoute,
    private mainApiService: MainApiService,
    private eventsService: EventsService) {}

  ngOnInit()
  {
    this.route.data.subscribe(r => {
      this.loadAccounts();
    })

    this.eventsService.operationsChanged$.subscribe(() => this.loadAccounts())
  }

  loadAccounts() {
    this.mainApiService.getAccounts().subscribe({
      next: acc => {
        this.accounts = acc;
      },
      error: err => {
        this.accounts = [];
      }
    })
  }
}
