import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { debounceTime, distinctUntilChanged, finalize, Subject } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Task, TaskPayload, TaskPriority, TaskStatus } from '../../models/task';
import { TaskService } from '../../services/task.service';
import { AuthService } from '../../services/auth.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './tasks.component.html',
  styleUrl: './tasks.component.css'
})
export class TasksComponent implements OnInit {
  tasks: Task[] = [];
  totalCount = 0;
  page = 1;
  pageSize = 10; 
  search = '';
  statusFilter = '';
  priorityFilter = '';
  loading = false;
  saving = false;
  editingId: number | null = null;
  priorityCounts: { priority: string; totalTasks: number }[] = [];

  private readonly fb = inject(FormBuilder);
  private readonly toast = inject(ToastService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly searchChanges = new Subject<string>();

  readonly form = this.fb.group({
    title: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.maxLength(1000)]],
    priority: ['Medium' as TaskPriority, Validators.required],
    dueDate: ['']
  });

  constructor(
    private taskService: TaskService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.searchChanges.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(() => this.applyFilters());

    this.loadTasks();
    this.loadCounts();
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  loadTasks(): void {
    this.loading = true;
    this.taskService.getTasks(this.search, this.statusFilter, this.priorityFilter, this.page, this.pageSize)
      .pipe(finalize(() => this.loading = false))
      .subscribe({
        next: result => {
          this.tasks = result.tasks ?? [];
          this.totalCount = result.totalCount ?? 0;
        },
        error: error => this.toast.error(this.getError(error))
      });
  }

  loadCounts(): void {
    this.taskService.countByPriority().subscribe({
      next: result => this.priorityCounts = result,
      error: error => this.toast.error(this.getError(error))
    });
  }

  applyFilters(): void {
    this.page = 1;
    this.loadTasks();
  }

  onSearchChange(search: string): void {
    this.searchChanges.next(search);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.error('Please fix the highlighted fields before saving.');
      return;
    }

    const value = this.form.getRawValue();
    const payload: TaskPayload = {
      title: value.title!.trim(),
      description: value.description?.trim() || null,
      priority: value.priority!,
      dueDate: value.dueDate || null
    };

    this.saving = true;
    const request = this.editingId === null
      ? this.taskService.createTask(payload)
      : this.taskService.updateTask(this.editingId, payload);

    request.pipe(finalize(() => this.saving = false)).subscribe({
      next: () => {
        this.toast.success(this.editingId === null
          ? 'Task created successfully.'
          : 'Task updated successfully.');
        this.resetForm();
        this.loadTasks();
        this.loadCounts();
      },
      error: error => this.toast.error(this.getError(error))
    });
  }

  edit(task: Task): void {
    if (task.status === 'Done') return;
    this.editingId = task.id;
    this.form.patchValue({
      title: task.title,
      description: task.description ?? '',
      priority: task.priority,
      dueDate: task.dueDate ? task.dueDate.substring(0, 10) : ''
    });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  resetForm(): void {
    this.editingId = null;
    this.form.reset({
      title: '',
      description: '',
      priority: 'Medium',
      dueDate: ''
    });
  }

  changeStatus(task: Task, newStatus: TaskStatus): void {
    this.taskService.changeStatus(task.id, newStatus).subscribe({
      next: () => {
        this.toast.success('Task status updated.');
        this.loadTasks();
        this.loadCounts();
      },
      error: error => this.toast.error(this.getError(error))
    });
  }

  deleteTask(task: Task): void {
    if (!window.confirm(`Delete "${task.title}"?`)) return;

    this.taskService.deleteTask(task.id).subscribe({
      next: () => {
        this.toast.success('Task deleted successfully.');
        if (this.tasks.length === 1 && this.page > 1) this.page--;
        this.loadTasks();
        this.loadCounts();
      },
      error: error => this.toast.error(this.getError(error))
    });
  }

  previousPage(): void {
    if (this.page > 1) {
      this.page--;
      this.loadTasks();
    }
  }

  nextPage(): void {
    if (this.page < this.totalPages) {
      this.page++;
      this.loadTasks();
    }
  }

  logout(): void {
    this.authService.logout();
  }

  private getError(error: any): string {
    return error?.error?.detail || error?.error?.message || error?.message || 'Something went wrong.';
  }
}