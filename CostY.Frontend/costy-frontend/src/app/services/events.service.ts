import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class EventsService {
  private operationsChangedSource = new Subject<void>();
  operationsChanged$ = this.operationsChangedSource.asObservable();

  notifyOperationsChanged(): void {
    this.operationsChangedSource.next();
  }
}
