export interface UserListItem {
    id: string;
    email: string;
    roles: string[];
}

export interface CreateUserRequest {
    email: string;
    password: string;
    role: 'Admin' | 'Advisor';
}