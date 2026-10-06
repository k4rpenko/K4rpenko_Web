import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})

export class ProjectService {
    http = inject(HttpClient)
    constructor() { }


    GetProjects(){
        return this.http.get<{projects: Project[]}>(`/api/home/project`,
            {
                withCredentials: true
            }
        );
    }

    GetProjectById(id: string | null){
        return this.http.get<{project: Project}>(`/api/home/project/${id}`,
            {
                withCredentials: true
            }
        );
    }
}