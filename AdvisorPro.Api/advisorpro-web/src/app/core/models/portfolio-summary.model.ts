export interface AssetBreakdown {
  assetType: string;
  totalValue: number;
}

export interface PortfolioSummary {
  clientId: string;
  totalValue: number;
  totalProfitLoss: number;
  assetBreakdown: AssetBreakdown[];
}
