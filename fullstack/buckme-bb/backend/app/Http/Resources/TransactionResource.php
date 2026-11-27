<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class TransactionResource extends JsonResource
{
    /**
     * Transform the resource into an array.
     *
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            "id" => $this->id,            
            "transaction_at" => $this->transaction_at,
            "note" => $this->note,
            "amount" => $this->amount,
            "sender_account_id" => $this->sender_account_id,
            "recipient_account_id" => $this->recipient_account_id,
            "sender_account" => new AccountResource($this->whenLoaded("senderAccount")),
            "recipient_account" => new AccountResource($this->whenLoaded("recipientAccount")),
        ];
    }
}
