export enum PolicyStatus {
    Active = 'Active',
    Expired = 'Expired',
    Cancelled = 'Cancelled',
    Pending = 'Pending'
}

export enum PolicyType {
    Auto = 'Auto',
    Home = 'Home',
    Life = 'Life',
    Health = 'Health',
    Travel = 'Travel'
}

export interface PolicyHolder {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    phone: string;
    address: string;
}

export interface Policy {
    id: number;
    policyNumber: string;
    type: PolicyType;
    premiumAmount: number;
    startDate: string; // Date comes as string from API
    endDate: string;
    status: PolicyStatus;
    policyHolderId: number;
    policyHolder?: PolicyHolder;
}
