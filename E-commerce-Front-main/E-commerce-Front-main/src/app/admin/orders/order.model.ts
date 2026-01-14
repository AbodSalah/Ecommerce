export interface Order {
  orderId: number;
  customerId: number;
  customerName: string;
  orderDate: string; 
  totalAmount: number;
  paymentStatus: 'Paid' | 'Failed' | 'Refunded';
  orderStatus: 'Pending' | 'Processing' | 'Shipped' | 'Delivered' | 'Cancelled';
}
