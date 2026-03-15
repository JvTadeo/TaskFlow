export interface ITask {
  id: string;
  title: string;
  description?: string;
  isCompleted: boolean;
  createdAt: string;
}

export interface ICreateTaskRequest {
  title: string;
  description?: string;
}

export interface IUpdateTaskRequest {
  title: string;
  description?: string;
  isCompleted: boolean;
}