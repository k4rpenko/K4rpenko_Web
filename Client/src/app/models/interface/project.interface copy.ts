interface Project {
    id?: string;
    name: string;
    description: string;
    service: string;
    images?: string[];
    tools?: string[];
    url: string;
    progress: number;
    IsActive: boolean;
}