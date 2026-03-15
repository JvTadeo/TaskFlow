import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { ITask, ICreateTaskRequest, IUpdateTaskRequest } from '../models/task.model';

@Injectable({
  providedIn: 'root',
})
export class TaskService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5182/api/task';

  // ---
  public getAll() {
    return this.http.get<ITask[]>(`${this.apiUrl}`);
  }
  public getById( id: string ) {
    return this.http.get<ITask>(`${this.apiUrl}/${id}`);
  }
  public create(dto: ICreateTaskRequest) {
    return this.http.post<ITask>(`${this.apiUrl}`, dto);
  }
  public update(id: string, dto: IUpdateTaskRequest) {
    return this.http.put<ITask>(`${this.apiUrl}/${id}`, dto);
  }
  public delete(id: string) {
    return this.http.delete<ITask>(`${this.apiUrl}/${id}`);
  }
}
