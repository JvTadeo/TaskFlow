import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { TaskService } from '../../core/services/task.service';
import { WebsocketService } from '../../core/services/websocket.service';
import { ITask, ICreateTaskRequest, IUpdateTaskRequest } from '../../core/models/task.model';
import { INotification } from '../../core/models/notification.model';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';

// --- Angular Material
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatBadgeModule } from '@angular/material/badge';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-dashboard',
  imports: [
    ReactiveFormsModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatBadgeModule,
    MatMenuModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent {
  // --- Private Properties ---
  private authService = inject(AuthService);
  private taskService = inject(TaskService);
  private wsService = inject(WebsocketService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  // --- Public Properties ---
  public tasks: ITask[] = [];
  public notifications: INotification[] = [];
  public isLoading = false;
  public isSubmitting = false;

  public wsSub!: Subscription;

  public userName = this.authService.getUserName();

  public form = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(3)]],
    description: ['']
  });

  // --- NgMethods ---
  ngOnInit() {
    this.loadTasks();
    this.connectWebSocket();
  }

  ngOnDestroy() {
    this.wsSub?.unsubscribe();
    this.wsService.disconnect();
  }

  // --- Public Methods ---
  public loadTasks() {
    this.isLoading = true;
    this.taskService.getAll().subscribe({
      next: (tasks) => {
        this.tasks = tasks;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }
  public createTask() {
    if (this.form.invalid) return;

    this.isSubmitting = true;

    const dto: ICreateTaskRequest = {
      title: this.form.value.title!,
      description: this.form.value.description || undefined
    };

    this.taskService.create(dto).subscribe({
      next: (task) => {
        this.tasks.unshift(task); // adiciona no topo da lista
        this.form.reset();
        this.isSubmitting = false;
        this.snackBar.open('Tarefa criada!', 'Fechar', { duration: 3000 });
      },
      error: () => {
        this.isSubmitting = false;
      }
    });
  }
  public toggleTask(task: ITask) {
    const dto: IUpdateTaskRequest = {
      title: task.title,
      description: task.description,
      isCompleted: !task.isCompleted
    };

    this.taskService.update(task.id, dto).subscribe({
      next: (updated) => {
        const index = this.tasks.findIndex(t => t.id === updated.id);
        if (index !== -1) this.tasks[index] = updated;
      }
    });
  }
  public deleteTask(id: string) {
    this.taskService.delete(id).subscribe({
      next: () => {
        this.tasks = this.tasks.filter(t => t.id !== id);
        this.snackBar.open('Tarefa removida!', 'Fechar', { duration: 3000 });
      }
    });
  }
  public connectWebSocket() {
    this.wsService.connect();

    this.wsSub = this.wsService.notification$.subscribe(notification => {
      this.notifications.unshift(notification); // adiciona no topo
      this.snackBar.open(`🔔 ${notification.message}`, 'Fechar', { duration: 4000 });
    });
  }
  public clearNotifications() {
    this.notifications = [];
  }
  public logout() {
    this.wsService.disconnect();
    this.authService.logout();
  }

  public get pendingCount() {
    return this.tasks.filter(t => !t.isCompleted).length;
  }
  public get notificationCount() {
    return this.notifications.length;
  }
}
