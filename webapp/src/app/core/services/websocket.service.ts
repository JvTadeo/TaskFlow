import { Injectable, OnDestroy } from '@angular/core';
import { Subject } from 'rxjs';
import { INotification } from '../models/notification.model';


@Injectable({
  providedIn: 'root',
})
export class WebsocketService implements OnDestroy {
  private socket!: WebSocket;

  // Subject que emite cada notificação recebida.
  private notificationSubject = new Subject<INotification>();
  notification$ = this.notificationSubject.asObservable();

  public connect() {
    const token = localStorage.getItem('token');
    this.socket = new WebSocket(`ws://localhost:5182/ws?access_token=${token}`);

    this.socket.onopen = () => {
      console.log('[WebSocket] - connected');
    };

    this.socket.onmessage = (event) => {
      const notification: INotification = JSON.parse(event.data);
      console.log(`[WebSocket] - received: ${JSON.stringify(notification)}`);

      this.notificationSubject.next(notification);
    };

    this.socket.onclose = () => {
      console.log('[WebSocket] - disconnected');
    };

    this.socket.onerror = (error) => {
      console.error('[WebSocket] - error: ', error);
    };
  }
  // ---
  public disconnect() {
    if (this.socket) {
      this.socket.close();
    };
  }

  ngOnDestroy(): void {
    this.disconnect();
  }
}
