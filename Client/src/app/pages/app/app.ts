import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ProjectService } from '../../SERVICE/API/Project/project.service';


@Component({
  imports: [CommonModule],
  selector: 'app-app',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  private readonly projectService = inject(ProjectService);

  data_projects = signal<Project>({} as Project);
  loading = signal(true);
  projectId: string | null = null;

  constructor(private route: ActivatedRoute) {
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');

      if (id) {
        this.projectId = id;
        this.getDatas();
      }
    });
  }

  getDatas(): void {
    if (!this.projectId) return;

    this.projectService.GetProjectById(this.projectId).subscribe({
      next: response => {
        this.data_projects.set(response.project);
        this.loading.set(false);
      },
      error: error => {
        window.location.href = '/';
        return;
      }
    });
  }
}