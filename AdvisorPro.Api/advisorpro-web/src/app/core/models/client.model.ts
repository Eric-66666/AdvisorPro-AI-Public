export interface ClientListItem {
  id: string;
  name: string;
  email: string;
  phone?: string | null;
  riskLevel: string;
  createdAt: string;
}

export interface ClientDetail {
  id: string;
  advisorId: string;
  name: string;
  email: string;
  phone?: string | null;
  riskLevel: string;
  investmentPreferences?: string | null;
  createdAt: string;
}

export interface CreateClientDto {
  name: string;
  email: string;
  phone?: string | null;
  riskLevel: string;
  investmentPreferences?: string | null;
}

export interface UpdateClientDto {
  name: string;
  email: string;
  phone?: string | null;
  riskLevel: string;
  investmentPreferences?: string | null
}