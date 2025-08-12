export interface User {
    id: string;
    name: string;
    email: string;
    subscriptionStatus: SubscriptionStatus;
}

export interface Service {
    id: string;
    name: string;
    description: string;
    price: number;
}

export interface Appointment {
    id: string;
    userId: string;
    serviceId: string;
    dateTime: Date;
}

export interface Subscription {
    id: string;
    userId: string;
    startDate: Date;
    endDate: Date;
    isActive: boolean;
    trialPeriod: boolean;
}

export enum SubscriptionStatus {
    Active = "Active",
    Inactive = "Inactive",
    Trial = "Trial"
}