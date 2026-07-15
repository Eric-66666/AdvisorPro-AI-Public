export interface Investment {
  id: string;
  clientId: string;
  assetType: string;
  symbol: string;
  units: number;
  averagePrice: number;
  currentPrice: number;
  positionValue: number;
  profitLoss: number;
  createdAt: string;
}

export interface CreateInvestmentDto {
  clientId: string;
  assetType: string;
  symbol: string;
  units: number;
  averagePrice: number;
  currentPrice: number;
}

export interface UpdateInvestmentDto {
  assetType: string;
  symbol: string;
  units: number;
  averagePrice: number;
  currentPrice: number;
}