<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

use function Illuminate\Support\now;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('transactions', function (Blueprint $table) {
            $table->id();
            $table->timestamp("transaction_at")->default(now());
            $table->string("note",255)->nullable();
            $table->decimal("amount");
            $table->foreignId("sender_account_id")->constrained("accounts","id");
            $table->foreignId("recipient_account_id")->constrained("accounts","id");
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('transactions');
    }
};
