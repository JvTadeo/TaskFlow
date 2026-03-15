import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { INotification } from '../models/notification.model';

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5182/api/notification';

  getAll() {
    return this.http.get<INotification[]>(this.apiUrl);
  }
}
