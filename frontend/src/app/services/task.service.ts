import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { Task, TaskPayload, TaskSearchResult } from '../models/task';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly apiUrl = 'http://localhost:5064/api/tasks';

  constructor(private http: HttpClient) {}

  getTasks(search: string, status: string, priority: string, page: number, pageSize: number): Observable<TaskSearchResult> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    if (search.trim()) params = params.set('search', search.trim());
    if (status) params = params.set('status', status);
    if (priority) params = params.set('priority', priority);

    return this.http.get<TaskSearchResult>(this.apiUrl, { params });
  }

  createTask(task: TaskPayload): Observable<unknown> {
    return this.http.post(this.apiUrl, task);
  }

  updateTask(id: number, task: TaskPayload): Observable<unknown> {
    return this.http.put(`${this.apiUrl}/${id}`, task);
  }

  changeStatus(id: number, newStatus: string): Observable<unknown> {
    return this.http.patch(`${this.apiUrl}/${id}/status`, { newStatus });
  }

  deleteTask(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  countByPriority(): Observable<{ priority: string; totalTasks: number }[]> {
    return this.http.get<{ Priority: string; TotalTasks: number }[]>(`${this.apiUrl}/count-by-priority`)
      .pipe(map(counts => counts.map(({ Priority, TotalTasks }) => ({
        priority: Priority,
        totalTasks: TotalTasks
      }))));
  }
}